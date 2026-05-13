using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.DeleteBooking;

public class DeleteBookingHandler(IBooking booking,IMapper mapper):IRequestHandler<DeleteBookingCommand,bool>
{
    public async Task<bool> Handle(DeleteBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult= await booking.GetBookingById(request.BookingId);
        if (bookingResult == null)
        {
            return false;
        }
        await booking.DeleteBooking(bookingResult);
        return true;
    }
}