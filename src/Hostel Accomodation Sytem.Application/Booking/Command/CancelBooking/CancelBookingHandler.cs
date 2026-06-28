using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CancelBooking;

public class CancelBookingHandler(IBooking Booking,IUnitofWork Unitof_work):IRequestHandler<CancelBookingCommand,bool>
{
    public async Task<bool> Handle(CancelBookingCommand request, CancellationToken cancellationToken)
    {
        await Booking.CancelBooking(request.Id);
        await Unitof_work.SaveChangesAsync(cancellationToken);
        return true;
    }
}