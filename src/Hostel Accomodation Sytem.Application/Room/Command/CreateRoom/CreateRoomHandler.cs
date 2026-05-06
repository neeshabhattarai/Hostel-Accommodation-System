using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;

public class CreateRoomHandler(IRoom roomRepo,IMapper mapper):IRequestHandler<CreateRoomCommand,ReadRoomDTO>
{
    public async Task<ReadRoomDTO> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var status=request.Room_Status=="closed"?Status.Closed:request.Room_Status=="open"?Status.Open:Status.Closed;
        request.Room_Status = null;
       var mapping= mapper.Map<Hostel_Accomodation_System.Domain.Entities.Room>(request);
       mapping.Room_Status = status;
       var result=await roomRepo.AddRoom(mapping);
       return(mapper.Map<ReadRoomDTO>(result));
    }
}