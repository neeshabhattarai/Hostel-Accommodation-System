using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using Hostel_Accomodation_Sytem.Application.Services;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRoom;

public class GetAllRoomHandler(IRoom room,IMapper mapper,IBookingExpirationServies bookingExpiration):IRequestHandler<GetAllRoomCommand,PageResult<ReadRoomDTO>>
{
    public async Task<PageResult<ReadRoomDTO>> Handle(GetAllRoomCommand request, CancellationToken cancellationToken)
    {
        await bookingExpiration.ExpireBookingsAsync();
       var result=await room.GetAllRooms(request.pageIndex, request.pageSize, request.search, request.orderBy,
            SortDirection.Desc.ToLower() == request.direction ? "desc" : "asc");
      var response= mapper.Map<List<ReadRoomDTO>>(result);
       return new PageResult<ReadRoomDTO>(response,result.Count,request.pageIndex, request.pageSize,request.orderBy,request.direction);
       }
    }