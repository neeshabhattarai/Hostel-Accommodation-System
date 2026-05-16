using System.Text.Json.Serialization;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingCommand:IRequest<string>
{
    public string CustomerEmail { get; set; }
    [JsonIgnore]
    public string? CustomerId { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public int RoomId { get; set; }
    public string PaymentId { get; set; }
    public int TotalPayments { get; set; }
    public int RoomPrice { get; set; }
    public int NoOfNights { get; set; }
    public string Remarks { get; set; }
}