using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetAllRooms;

public class GetAllRoomsHandler(IRoom room,IMapper Mapper):IRequestHandler<GetAllRoomsCommand,List<ReadRoomDTO>>
{
    
    public async Task<List<ReadRoomDTO>> Handle(GetAllRoomsCommand request, CancellationToken cancellationToken)
    {
      var response= await room.GetAllRooms();
      var result = Mapper.Map<List<ReadRoomDTO>>(response);
      return result;
    }
}