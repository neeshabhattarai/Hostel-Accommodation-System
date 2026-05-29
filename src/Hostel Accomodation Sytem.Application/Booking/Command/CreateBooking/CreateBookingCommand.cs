using System.Text.Json.Serialization;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingCommand:IRequest<object>
{
    [JsonIgnore]
    public string? CustomerId { get; set; }

    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    public string CheckInDate { get; set; }
    public string CheckOutDate { get; set; }
    public int RoomId { get; set; }
    public int TotalPayments { get; set; }
    public int RoomPrice { get; set; }
    public int NoofNights { get; set; }
}