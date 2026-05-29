using Hostel_Accomodation_System.Domain.Constant;
using Stripe;
using Hostel_Accomodation_System.Domain.Repository;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Stripe.Checkout;
using SessionService = Stripe.Checkout.SessionService;
namespace Hostel_Accomodation_System.Infastructure.Repository;
public class StripePaymentService : IStripePayment
{
    public StripePaymentService(IOptions<StripeKey>  stripeKey)
    {
        StripeConfiguration.ApiKey = stripeKey.Value.SecretKey;
    }

    public async Task<string> CreatePaymentIntent(
        int amount,
        string bookingId,
        int roomId,
        int nights,
        DateTime checkIn,
        DateTime checkOut,
        int roomPrice
    )
    {
        var options = new SessionCreateOptions
        {
            PaymentMethodTypes =
                new List<string>
                {
                    "card"
                },

            Mode = "payment",

            SuccessUrl =
                "http://localhost:5173/payment-success?session_id={CHECKOUT_SESSION_ID}",

            CancelUrl =
                "http://localhost:5173/payment-cancel",

            LineItems =
                new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Quantity = 1,

                        PriceData =
                            new SessionLineItemPriceDataOptions
                            {
                                Currency = "usd",

                                UnitAmount =
                                    amount * 100,

                                ProductData =
                                    new SessionLineItemPriceDataProductDataOptions
                                    {
                                        Name =
                                            "Hostel Booking"
                                    }
                            }
                    }
                },

            // IMPORTANT
            Metadata =
                new Dictionary<string, string>
                {
                    {
                        "bookingId",
                        bookingId
                    },

                    {
                        "roomId",
                        roomId.ToString()
                    },

                    {
                        "nights",
                        nights.ToString()
                    },

                    {
                        "checkIn",
                        checkIn.ToString("o")
                    },

                    {
                        "checkOut",
                        checkOut.ToString("o")
                    }
                }
        };

        var service = new SessionService();

        var session =
            await service.CreateAsync(options);

        return session.Id;
    }
}