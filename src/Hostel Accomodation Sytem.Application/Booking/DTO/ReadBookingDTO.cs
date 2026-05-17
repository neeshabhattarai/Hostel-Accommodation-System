using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;

namespace Hostel_Accomodation_Sytem.Application.Booking.Mapper;

public class ReadBookingDTO
{
    public string BookingId { get; set; }=Guid.NewGuid().ToString();
    public string CustomerId { get; set; }
    public string CustomerName { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public List<ReadRoomDTO> Rooms { get; set; } 
    public ReadTransactionDTO Transaction { get; set; }
    public string PaymentId { get; set; }
    public string BookingStatus { get; set; }
    public string PaymentStatus { get; set; }
    
}