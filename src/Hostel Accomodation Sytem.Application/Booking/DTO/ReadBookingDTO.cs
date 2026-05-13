using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Booking.Mapper;

public class ReadBookingDTO
{
    public string BookingId { get; set; }=Guid.NewGuid().ToString();
    public string CustomerId { get; set; }
    public Customer Customer { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public List<ReadRoomDTO> Rooms { get; set; } 
    public Transaction Transaction { get; set; }
    public string PaymentId { get; set; }
}