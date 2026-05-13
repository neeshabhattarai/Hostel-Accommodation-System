using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBooking;

public class GetAllBookingCommand:IRequest<PageResult<ReadBookingDTO>>
{
    public DateTime? search { get; set; }
    public string? sortBy { get; set; }
    public int pageIndex { get; set; }
    public int pageSize { get; set; }
    public string? direction { get; set; }
}