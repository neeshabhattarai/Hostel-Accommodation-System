using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IBooking
{
    (List<Booking>, int count) GetAllBooking(DateTime? search, int pageNumber, int pageSize,string orderBy,string direction);
    Task<Booking?> GetBookingById(string id);
    Task<string> AddBooking(Booking booking);
    Task<Booking?> UpdateBooking(Booking booking);
    void DeleteBooking(Booking booking);
    Task<List<Booking?>> GetByCustomerId(string customerId);
    Task<List<Booking>> GetExpiredConfirmedBookingsAsync();
    Task<List<Booking>> GetExpiredBookingsPendingAsync();
    Task<List<Booking?>> GetAllBookingForRecommend();
    Task CancelBooking(string id);
}