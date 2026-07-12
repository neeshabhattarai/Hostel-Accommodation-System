using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRooms;

public class GetAllRoomsCommand:IRequest<List<ReadRoomDTO>>
{
    
}