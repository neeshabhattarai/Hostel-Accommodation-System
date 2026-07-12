using System.Globalization;
using System.Net;
using System.Runtime.InteropServices.JavaScript;
using Hostel_Accomodation_System.Constant;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/stripe/[action]")]
[Authorize]
public class StripeWebHook:ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly StripeKey _stripeKey;
    private readonly IUnitofWork _unitOfWork;
    private readonly HostelDb _context;
    
    
    public StripeWebHook(IConfiguration configuration,IOptions<StripeKey> stripeKey,IUnitofWork UnitOfWork,HostelDb _context)
    {
        _configuration = configuration;
        _stripeKey = stripeKey.Value;
        _unitOfWork = UnitOfWork;
        this._context = _context;
    }
    [HttpPost]
    [Route("webhook")]
public async Task<IActionResult> Get()
{
    var response = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
    var webHookSecret = _stripeKey.WebHook;

    try
    {
        var stripeEvent = EventUtility.ConstructEvent(
            EventUtility.ParseEvent(response).ToJson(),
            Request.Headers["Stripe-Signature"],
            webHookSecret
        );

        // ✅ Payment Succeeded
        if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
        {
            var result = stripeEvent.Data.Object as PaymentIntent;

            if (result == null || !result.Metadata.ContainsKey("BookingId"))
                return BadRequest("Missing BookingId in metadata");

            var bookingId = result.Metadata["BookingId"];
            var guest = result.Metadata["Guests"];
            
            var booking = await _unitOfWork.Booking.GetBookingById(bookingId);
            if (booking == null) return NotFound("Booking not found");

            booking.BookingStatus = BookingStatus.Confirmed;
            booking.PaymentStatus = PaymentStatus.Paid;

            var payment = await _unitOfWork.Payment.GetPaymentByBookingId(booking.BookingId);
            if (payment == null) return NotFound("Payment not found");

            payment.PaymentStatus = PaymentStatus.Paid;

            var transaction = new Hostel_Accomodation_System.Domain.Entities.Transaction
            {
                Remarks   = "Payment successful",
                PaymentId = payment.PaymentId,
                BookingId = booking.BookingId,
            };
            var room=await _unitOfWork.Room.GetRoomById(booking.RoomId);
            

            await _unitOfWork.Transaction.AddTransaction(transaction);
            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        // ✅ Payment Failed
        else if (stripeEvent.Type == EventTypes.PaymentIntentPaymentFailed)
        {
            var result = stripeEvent.Data.Object as PaymentIntent;

            if (result == null || !result.Metadata.ContainsKey("BookingId"))
                return BadRequest("Missing BookingId in metadata");

            var bookingId = result.Metadata["BookingId"];

            var booking = await _unitOfWork.Booking.GetBookingById(bookingId);
            if (booking == null) return NotFound("Booking not found");

            booking.BookingStatus = BookingStatus.Cancelled;
            booking.PaymentStatus = PaymentStatus.Failed;

            var payment = await _unitOfWork.Payment.GetPaymentByBookingId(booking.BookingId);
            if (payment != null)
                payment.PaymentStatus = PaymentStatus.Failed;

            await _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        return Ok();
    }
    catch (StripeException e)
    {
        return BadRequest($"Stripe error: {e.Message}");
    }
    catch (Exception e)
    {
        return StatusCode(500, $"Server error: {e.Message}");
    }
}
    // Add this NEW endpoint to your StripeController
    [HttpPost("create-checkout-session")]
    public async Task<IActionResult> CreateCheckoutSession([FromBody] CheckoutRequest request)
    {
            var checkIn = DateTime.Parse(request.CheckIn).ToUniversalTime();
            var checkOut = DateTime.Parse(request.CheckOut).ToUniversalTime();
            
            var hasOverlap = await _context.Bookings.AnyAsync(b =>
                b.RoomId == short.Parse(request.RoomId) &&
                b.BookingStatus == BookingStatus.Confirmed &&
                checkIn < b.CheckOutDate &&
                checkOut > b.CheckInDate);
            if (hasOverlap)
            {
                return BadRequest(new {message="Booking Already exists at given date"});
            }
        try
        {
            StripeConfiguration.ApiKey = _stripeKey.SecretKey; // use your injected config

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string>
                {
                    "card"
                },

                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Quantity = 1,

                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency = "npr",

                            UnitAmount = (long)(request.Amount * 100),

                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = request.RoomName
                            }
                        }
                    }
                },

                Mode = "payment",

                SuccessUrl = request.SuccessUrl,
                CancelUrl = request.CancelUrl,

                // 🔥 IMPORTANT
                Metadata = new Dictionary<string, string>
                {
                    { "nights", request.Nights.ToString() },
                    { "guests", request.Guests.ToString() },
                    { "checkIn", request.CheckIn },
                    { "checkOut", request.CheckOut },
                    {"roomId", request.RoomId },
                    {"bookingId", request.BookingId },
                    
                }
            };

            var service = new SessionService();
            var session = await service.CreateAsync(options);

            return Ok(new { url=session.Url }); // ← frontend reads this URL
        }
        catch (Exception e)
        {
            return StatusCode(500, e.Message);
        }
    }
    [HttpGet("session")]
    public async Task<IActionResult> GetSession([FromQuery] string id)
    {
        StripeConfiguration.ApiKey = _stripeKey.SecretKey;
        var service = new SessionService();
        var session = await service.GetAsync(id, new SessionGetOptions
        {
            Expand = new List<string> { "payment_intent", "payment_intent.payment_method" }
        });

        return Ok(session);
    }
}