using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingById;

public class GetBookingByIdCommand(string id):IRequest<ReadBookingDTO?>
{
    public string Id = id;
}