using System.Security.Claims;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Service;
using Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;
using Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;
using Hostel_Accomodation_Sytem.Application.Payment.Queries.GetAllPayments;
using Hostel_Accomodation_Sytem.Application.Payment.Queries.GetPaymentById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;

namespace Hostel_Accomodation_System.Controller;

[ApiController]
[Route("api/[action]")]
[Authorize]
public class PaymentController(
    IMediator mediator,
    UserManager<User> userManager,
    IOptions<StripeKey> _stripeKey
) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPayments(
        [FromQuery] GetAllPaymentCommand command
    )
    {
        var result = await mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPaymentById(
        [FromRoute] string id
    )
    {
        var result = await mediator.Send(
            new GetPaymentByIdCommand(id)
        );

        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> CreatePayment(
        [FromBody] VerifyPaymentRequest request
    )
    {
        try
        {
            // CHECK AUTH
            if (!User.Identity!.IsAuthenticated)
            {
                return Unauthorized(
                    "User not authenticated"
                );
            }

            // VALIDATE REQUEST
            if (
                request == null
                || string.IsNullOrWhiteSpace(
                    request.SessionId
                )
            )
            {
                return BadRequest(
                    "SessionId is required"
                );
            }

            StripeConfiguration.ApiKey =
                _stripeKey.Value.SecretKey;

            var service = new SessionService();

            // GET STRIPE SESSION
            var session = await service.GetAsync(
                request.SessionId
            );

            if (session == null)
            {
                return BadRequest(
                    "Stripe session not found"
                );
            }

            // VERIFY PAYMENT
            if (session.PaymentStatus != "paid")
            {
                return BadRequest(
                    "Payment not completed"
                );
            }
Console.WriteLine(session.Metadata["bookingId"]);
            // SAFE METADATA EXTRACTION
           var bookingId=session.Metadata["bookingId"].ToString();
            var nightsString=session.Metadata["nights"];
            var checkInString=session.Metadata["checkIn"];
            var checkOutString=session.Metadata["checkOut"];
            var guestString=session.Metadata["guests"];
            var nights = int.Parse(nightsString);
            var checkIn = DateTime.SpecifyKind(DateTime.Parse(checkInString), DateTimeKind.Utc);
            var checkOut = DateTime.SpecifyKind(DateTime.Parse(checkOutString), DateTimeKind.Utc);
            // PARSE VALUES
            

            // GET USER CLAIMS
            var customerEmail = User.Claims
                .FirstOrDefault(
                    x => x.Type == ClaimTypes.Email
                )
                ?.Value;

            var customerId = User.Claims
                .FirstOrDefault(
                    x =>
                        x.Type
                        == ClaimTypes.NameIdentifier
                )
                ?.Value;

            if (string.IsNullOrWhiteSpace(customerId))
            {
                return Unauthorized(
                    "CustomerId missing"
                );
            }

            // CREATE COMMAND
            var command = new CreatePaymentCommand
            {
                CustomerEmail = customerEmail,
                CustomerId = customerId,
                BookingId = bookingId,
                CheckInDate = checkIn,
                CheckOutDate = checkOut,
                NoofNights = nights,
                Guest = Int32.Parse(guestString),
                TotalPayments = (int)(
                    (session.AmountTotal ?? 0) / 100m
                ),
                StripePaymentIntentId = session.PaymentIntentId,
            };

            var id = await mediator.Send(command);

            return Ok(
                new
                {
                    paymentId = id,
                    message =
                        "Payment verified successfully"
                }
            );
        }
        catch (Exception ex)
        {
            return BadRequest(
                new
                {
                    error = ex.Message
                }
            );
        }
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(PaymentIntent),
        StatusCodes.Status200OK
    )]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest
    )]
    [ProducesResponseType(
        StatusCodes.Status404NotFound
    )]
    public async Task<IActionResult> GetPayment(
        [FromQuery] string client_secret
    )
    {
        if (
            string.IsNullOrWhiteSpace(
                client_secret
            )
        )
        {
            return BadRequest(
                "client_secret is required."
            );
        }

        // FORMAT:
        // pi_xxx_secret_xxx

        var parts = client_secret.Split(
            "_secret_"
        );

        if (parts.Length != 2)
        {
            return BadRequest(
                "Invalid client_secret format."
            );
        }

        var paymentIntentId = parts[0];

        var options = new PaymentIntentGetOptions
        {
            Expand = new List<string>
            {
                "payment_method"
            }
        };
        var _paymentIntentService=new PaymentIntentService();
        var paymentIntent =
            await _paymentIntentService.GetAsync(
                paymentIntentId,
                options
            );

        if (paymentIntent == null)
        {
            return NotFound(
                "PaymentIntent not found."
            );
        }

        return Ok(paymentIntent);
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent
    )]
    [ProducesResponseType(
        StatusCodes.Status404NotFound
    )]
    public async Task<IActionResult> DeletePayment(
        [FromRoute] string id
    )
    {
        var result = await mediator.Send(
            new DeletePaymentCommand(id)
        );

        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}