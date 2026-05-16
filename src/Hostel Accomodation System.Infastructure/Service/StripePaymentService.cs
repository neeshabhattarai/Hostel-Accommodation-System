using Stripe;
using Hostel_Accomodation_System.Domain.Repository;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class StripePaymentService:IStripePayment
{
    public async Task<string> CreatePaymentIntent(decimal amount,string bookingId)
    {
        var paymentIntent = new PaymentIntentCreateOptions
        {
            Amount = (long)(amount * 100),
            Currency = "usd",
            PaymentMethodTypes = new() { "card" },
            Metadata =  new Dictionary<string, string>
            {
                { "BookingId", bookingId }
            }
        };
        var paymentService = new PaymentIntentService();
       var details=await paymentService.CreateAsync(paymentIntent);
       return details.ClientSecret;
    }
}