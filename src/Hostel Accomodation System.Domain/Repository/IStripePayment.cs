namespace Hostel_Accomodation_System.Domain.Repository;

public interface IStripePayment
{
    Task<string> CreatePaymentIntent(decimal amount, string BookingId);
}