namespace Hostel_Accomodation_System.Domain.Repository;

public interface IStripePayment
{Task<string> CreatePaymentIntent(
        int amount, 
        string bookingId,
        int roomId,
        int nights,
        DateTime checkIn,
        DateTime checkOut,
        int roomPrice
    );
}