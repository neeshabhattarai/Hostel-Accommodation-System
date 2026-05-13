using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.DeleteBooking;

public class DeleteBookingCommand(string id):IRequest<bool>
{
    public string BookingId = id;
}