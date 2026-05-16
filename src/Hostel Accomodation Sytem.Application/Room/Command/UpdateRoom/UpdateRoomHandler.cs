using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;

public class UpdateRoomHandler(IMapper mapper,IUnitofWork unitofWork):IRequestHandler<UpdateRoomCommand,ReadRoomDTO?>
{
    public async Task<ReadRoomDTO?> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var result = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Room>(request);
        if (request.Room_Id == null)
        {
            return null;
        }
       var response= await unitofWork.Room.UpdateRoom(result);
       await unitofWork.SaveChangesAsync(CancellationToken.None);
       if (response == null)
       {
           return null;
       }
       return mapper.Map<ReadRoomDTO>(response);
    }
}