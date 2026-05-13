using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBooking;

public class GetAllBookingHandler(IBooking booking,IMapper mapper):IRequestHandler<GetAllBookingCommand,PageResult<ReadBookingDTO>>
{
    public async Task<PageResult<ReadBookingDTO>> Handle(GetAllBookingCommand request, CancellationToken cancellationToken)
    {
        var sortDirection = request.direction == null ? SortDirection.Asc.ToLower() :
            request.direction == SortDirection.Desc.ToLower() ? SortDirection.Desc.ToLower() :
            SortDirection.Asc.ToLower();
        var (list,count)= booking.GetAllBooking(request.search, request.pageIndex, request.pageSize,request.sortBy, sortDirection);
        var mapperResult=mapper.Map<List<ReadBookingDTO>>(list);
        return new PageResult<ReadBookingDTO>(mapperResult,count, request.pageSize, request.pageIndex,request.sortBy, sortDirection);
    }
}