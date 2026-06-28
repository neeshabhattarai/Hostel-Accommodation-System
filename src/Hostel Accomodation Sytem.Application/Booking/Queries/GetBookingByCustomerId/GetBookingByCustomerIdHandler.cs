using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingByCustomerId;

public class GetBookingByCustomerIdHandler(IBooking Booking,IMapper mapper):IRequestHandler<GetBookingByCustomerIdCommand,List<BookingDTO?>>
{
    
    public async Task<List<BookingDTO?>> Handle(GetBookingByCustomerIdCommand request, CancellationToken cancellationToken)
    {
       var result=await Booking.GetByCustomerId(request.Id);
       if (result == null)
       {
           return null;
       }
     var response=  mapper.Map<List<BookingDTO>>(result);
     return response;
    }
}