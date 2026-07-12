using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBookings;

public class GetAllBookingHandler(IBooking Booking,IMapper Mapper):IRequestHandler<GetAllBookingsCommand,List<BookingDTO>>
{
    
    public async Task<List<BookingDTO>> Handle(GetAllBookingsCommand request, CancellationToken cancellationToken)
    {
        var result=await Booking.GetAllBookingForRecommend();
        var res = Mapper.Map<List<BookingDTO>>(result);
        return res;
    }
}