using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingById;

public class GetBookingByIdHandler(IBooking booking,IMapper mapper):IRequestHandler<GetBookingByIdCommand,ReadBookingDTO?>
{
    public async Task<ReadBookingDTO?> Handle(GetBookingByIdCommand request, CancellationToken cancellationToken)
    {
       var result=await booking.GetBookingById(request.Id);
       if (result == null)
       {
           return null;
       }
       return mapper.Map<ReadBookingDTO>(result);
    }
}