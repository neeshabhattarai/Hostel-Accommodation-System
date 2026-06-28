using System.Text.Json.Serialization;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;

public class UpdateBookingCommand:IRequest<ReadBookingDTO?>
{
    [JsonIgnore]
    public string? BookingId { get; set; }
    
    public DateTime BookingDate { get; set; } = new DateTime();
    public string CheckInDate { get; set; }
    public string CheckOutDate { get; set; }
}