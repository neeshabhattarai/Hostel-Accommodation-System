using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.DeleteRoom;

public class DeleteRoomCommand(int id):IRequest<bool>
{
    public int Id { get; } = id;
}