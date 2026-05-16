using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.DeleteRoom;

public class DeleteRoomHandler(IUnitofWork unitofWork):IRequestHandler<DeleteRoomCommand,bool>
{
    public async Task<bool> Handle(DeleteRoomCommand request, CancellationToken cancellationToken)
    {
        var result =await unitofWork.Room.GetRoomById(request.Id);
        if (result == null)
        {
            return false;
        }
        unitofWork.Room.DeleteRoom(result);
       await unitofWork.SaveChangesAsync(CancellationToken.None);
        return true;
    }
}