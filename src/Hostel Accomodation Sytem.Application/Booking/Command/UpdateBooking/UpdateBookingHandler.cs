using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;

public class UpdateBookingHandler(IUnitofWork unitOfWork,IMapper mapper):IRequestHandler<UpdateBookingCommand,ReadBookingDTO?>
{
    public async Task<ReadBookingDTO?> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult=mapper.Map<Hostel_Accomodation_System.Domain.Entities.Booking>(request);
        var result=await unitOfWork.Booking.UpdateBooking(bookingResult);
        if (result == null)
        {
            return null;
        }
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return  mapper.Map<ReadBookingDTO>(result);
    }
}