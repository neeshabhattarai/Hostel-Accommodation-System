using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;

public class UpdateHostelHandler(IHostel hostel,IMapper _mapper):IRequestHandler<UpdateHostelCommand,ReadHostelDTO>
{
    public async Task<ReadHostelDTO> Handle(UpdateHostelCommand request, CancellationToken cancellationToken)
    {
        var result = _mapper.Map<Hostel_Accomodation_System.Domain.Entities.Hostel>(request);
       var response=await hostel.UpdateHostel(result);
       return(_mapper.Map<ReadHostelDTO>(response));
        
    }
}