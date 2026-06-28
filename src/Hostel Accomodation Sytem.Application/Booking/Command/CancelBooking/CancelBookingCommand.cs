using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CancelBooking;

public class CancelBookingCommand(string id):IRequest<bool>
{
    public string Id = id;
}