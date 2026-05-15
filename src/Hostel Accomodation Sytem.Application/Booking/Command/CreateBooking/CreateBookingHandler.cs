using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingHandler(IMapper mapper,IUnitofWork unitOfWork):IRequestHandler<CreateBookingCommand,string>
{
    public async Task<string> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Booking>(request);
        var result=await unitOfWork.booking.AddBooking(bookingResult);
        await unitOfWork.SaveChangesAsync();
        return result;
    }
}