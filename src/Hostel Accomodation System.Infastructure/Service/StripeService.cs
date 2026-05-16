using Hostel_Accomodation_System.Domain.Constant;
using Microsoft.Extensions.Options;
using Stripe;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class StripeService
{
    
    public StripeService(IOptions<StripeKey> stripeKey)
    {
        StripeConfiguration.ApiKey = stripeKey.Value.SecretKey;
    }
}