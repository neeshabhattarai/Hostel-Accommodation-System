using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;

namespace Hostel_Accomodation_Sytem.Application.Services;

public interface IBookingExpirationServies
{
    Task ExpireBookingsAsync();
    
}

public class BookingExpirationServies(IBooking _bookingRepository,IUnitofWork _unitOfWork):IBookingExpirationServies
{
    public async Task ExpireBookingsAsync()
    {
        var expiredBookings = await _bookingRepository.GetExpiredConfirmedBookingsAsync();
        var cancelledBooking = await _bookingRepository.GetExpiredBookingsPendingAsync();
        var room = await _unitOfWork.Room.GetAllRooms();
        foreach (var singleRoom in room)
        {
            singleRoom.CurrentOccupancy = 0;
        }
        
        foreach (var booking in expiredBookings)
        {
            booking.BookingStatus = BookingStatus.Completed;
        }
        foreach (var booking in cancelledBooking)
        {
            booking.BookingStatus = BookingStatus.Cancelled;
        }
        
        
        await _unitOfWork.SaveChangesAsync(CancellationToken.None);
    }
    
}