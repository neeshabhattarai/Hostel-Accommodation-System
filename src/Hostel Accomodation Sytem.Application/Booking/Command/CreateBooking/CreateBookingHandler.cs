using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingHandler(IMapper mapper,IBooking booking):IRequestHandler<CreateBookingCommand,string>
{
    public async Task<string> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Booking>(request);
        var result=await booking.AddBooking(bookingResult);
        return result;
    }
}