using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingCommand:IRequest<string>
{
    public string? CustomerId { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int RoomId { get; set; }
    public string PaymentId { get; set; }=Guid.NewGuid().ToString();
}