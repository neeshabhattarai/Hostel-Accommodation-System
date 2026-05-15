using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.DeleteBooking;

public class DeleteBookingHandler(IUnitofWork unitOfWork,IMapper mapper):IRequestHandler<DeleteBookingCommand,bool>
{
    public async Task<bool> Handle(DeleteBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult= await unitOfWork.booking.GetBookingById(request.BookingId);
        if (bookingResult == null)
        {
            return false;
        }
         unitOfWork.booking.DeleteBooking(bookingResult);
         await unitOfWork.SaveChangesAsync();
        return true;
    }
}