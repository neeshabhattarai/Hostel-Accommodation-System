using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Booking.Mapper;

public class BookingDTO
{
    public string BookingId { get; set; }=Guid.NewGuid().ToString();
    public string CustomerId { get; set; }
    public string CustomerName { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public ReadRoomDTO Room { get; set; }
    public string BookingStatus { get; set; }
    public string PaymentStatus { get; set; }
} 