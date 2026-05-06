using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.DeleteRoom;

public class DeleteRoomHandler(IRoom room):IRequestHandler<DeleteRoomCommand,bool>
{
    public async Task<bool> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var result =await room.GetRoomById(request.Id);
        if (result == null)
        {
            return false;
        }
       await room.DeleteRoom(result);
        return true;
    }
}