using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetRoomById;

public class GetRoomByIdHandler(IMapper mapper,IRoom roomRepo):IRequestHandler<GetRoomByIdCommand,ReadRoomDTO>
{
    public async Task<ReadRoomDTO> Handle(GetRoomByIdCommand request, CancellationToken cancellationToken)
    {
       var result=await roomRepo.GetRoomById(request.Id);
       var response=mapper.Map<ReadRoomDTO>(result);
       return response;
    }
}