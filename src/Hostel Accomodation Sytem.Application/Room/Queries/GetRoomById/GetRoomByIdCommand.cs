using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetRoomById;

public class GetRoomByIdCommand(int id):IRequest<ReadRoomDTO>
{
    public int Id { get; } = id;
}