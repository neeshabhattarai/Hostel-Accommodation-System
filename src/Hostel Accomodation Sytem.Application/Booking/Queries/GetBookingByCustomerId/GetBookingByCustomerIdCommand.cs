using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingByCustomerId;

public class GetBookingByCustomerIdCommand(string id):IRequest<List<BookingDTO?>>
{
    public string Id = id;   
}