using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;

public class UpdateBookingHandler(IBooking booking,IMapper mapper):IRequestHandler<UpdateBookingCommand,ReadBookingDTO?>
{
    public async Task<ReadBookingDTO?> Handle(UpdateBookingCommand request, CancellationToken cancellationToken)
    {
        var bookingResult=mapper.Map<Hostel_Accomodation_System.Domain.Entities.Booking>(request);
        var result=await booking.UpdateBooking(bookingResult);
        if (result == null)
        {
            return null;
        }
        return  mapper.Map<ReadBookingDTO>(result);
    }
}