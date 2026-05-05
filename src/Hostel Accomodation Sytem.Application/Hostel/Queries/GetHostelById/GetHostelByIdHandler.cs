using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetHostelById;

public class GetHostelByIdHandler(IHostel hostel,IMapper _mapper):IRequestHandler<GetHostelByIdCommand,ReadHostelDTO>
{
    public async Task<ReadHostelDTO> Handle(GetHostelByIdCommand request, CancellationToken cancellationToken)
    {
      var result= await hostel.GetHostelById(request.Id);
     var response= _mapper.Map<ReadHostelDTO>(result);
     return response;
    }
}