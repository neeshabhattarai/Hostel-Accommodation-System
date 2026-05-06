using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRoom;

public class GetAllRoomCommand:IRequest<PageResult<ReadRoomDTO>>
{
    public int pageIndex{ get; set; }
    public int pageSize { get; set; }
    public string? search{ get; set; }
    public string? orderBy{ get; set; }
    public string? direction { get; set; }

}