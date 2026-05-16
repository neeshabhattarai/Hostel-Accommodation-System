using System.Net;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;

namespace Hostel_Accomodation_System.Controller;
[ApiController]
[Route("api/stripe/webhook")]
public class StripeWebHook:ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly StripeKey _stripeKey;
    private readonly IUnitofWork _unitOfWork;


    public StripeWebHook(IConfiguration configuration,IOptions<StripeKey> stripeKey,IUnitofWork UnitOfWork)
    {
        _configuration = configuration;
        _stripeKey = stripeKey.Value;
        _unitOfWork = UnitOfWork;
    }
    [HttpPost]
    public async Task<IActionResult> Get()
    {
        var response=new StreamReader(HttpContext.Request.Body).ReadToEnd();
        var webBookSecret = _stripeKey.WebHook;
        Event stripeEvent;
        try
        {
          stripeEvent=  EventUtility.ConstructEvent(EventUtility.ParseEvent(response).ToJson(),Request.Headers["Stripe-Signature"],webBookSecret);
        

        if (stripeEvent.Type == EventTypes.PaymentIntentSucceeded)
        {
            var result=stripeEvent.Data.Object as PaymentIntent;
            if (result==null ||
                !result.Metadata.ContainsKey("BookingId"))
            {
                return BadRequest();
            }


            var bookingId = result.Metadata["BookingId"];
            var updatedBookingId = await _unitOfWork.Booking.GetBookingById(bookingId);
            updatedBookingId.BookingStatus = BookingStatus.Confirmed;
            updatedBookingId.PaymentStatus = PaymentStatus.Paid;
            var paymentByBookingId = await _unitOfWork.Payment.GetPaymentByBookingId(updatedBookingId.BookingId);
            paymentByBookingId.PaymentStatus = PaymentStatus.Paid;
            var transaction = new Hostel_Accomodation_System.Domain.Entities.Transaction
            {
                Remarks = "Payment successful",
                PaymentId = paymentByBookingId.PaymentId,
                BookingId = updatedBookingId.BookingId,
            };
          await  _unitOfWork.Transaction.AddTransaction(transaction);
          await  _unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
        else
        {
            var result=stripeEvent.Data.Object as PaymentIntent;
            var bookingId = result.Metadata["BookingId"];
            if (bookingId == null)
            {
                return BadRequest();
            }
            var updatedBookingId = await _unitOfWork.Booking.GetBookingById(bookingId);
            if (updatedBookingId == null)
            {
                return NotFound();
            }
            updatedBookingId.BookingStatus = BookingStatus.Cancelled;
            updatedBookingId.PaymentStatus = PaymentStatus.Failed;
            var paymentByBookingId = await _unitOfWork.Payment.GetPaymentByBookingId(updatedBookingId.BookingId);
            paymentByBookingId.PaymentStatus = PaymentStatus.Failed;
          await  _unitOfWork.SaveChangesAsync(CancellationToken.None);
            
        }
        
        return Ok();
        }
        catch (Exception e)
        {
            return BadRequest(e.Message);
        }
    }
}