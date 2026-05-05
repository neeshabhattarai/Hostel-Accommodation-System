using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Hostel.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;

public class CreateHostelHandler(IHostel hostelRepo,IMapper mapper):IRequestHandler<CreateHostelCommand,ReadHostelDTO>
{
    public async Task<ReadHostelDTO> Handle(CreateHostelCommand request, CancellationToken cancellationToken)
    {
       var result= mapper.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(request);
       var response=await hostelRepo.AddHostel(result);
       var dto=mapper.Map<ReadHostelDTO>(response);
       return dto;
    }
}