using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;

public class UpdateRoomHandler(IMapper mapper,IRoom roomRepo):IRequestHandler<UpdateRoomCommand,ReadRoomDTO>
{
    public async Task<ReadRoomDTO> Handle(UpdateRoomCommand request, CancellationToken cancellationToken)
    {
        var result = mapper.Map<Hostel_Accomodation_System.Domain.Entities.Room>(request);
       var response= await roomRepo.UpdateRoom(result);
       return mapper.Map<ReadRoomDTO>(response);
    }
}