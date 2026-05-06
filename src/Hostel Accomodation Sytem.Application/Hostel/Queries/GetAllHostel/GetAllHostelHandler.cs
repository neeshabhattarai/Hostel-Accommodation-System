using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;

public class GetAllHostelHandler(IHostel hostel,IMapper _mapper):IRequestHandler<GetAllHostelCommand,PageResult<ReadHostelDTO>>
{
    public async Task<PageResult<ReadHostelDTO>> Handle(GetAllHostelCommand request, CancellationToken cancellationToken)
    {
        var direction = SortDirection.Desc == request._direction ? "desc" : "asc";
      var (result,total)=  hostel.GetAllHostels(request._search,request._pageNumber, request._pageSize,request._orderBy,direction);
      var response=_mapper.Map<List<ReadHostelDTO>>(result);
      return new PageResult<ReadHostelDTO>(response,total,request._pageSize,request._pageNumber,request._orderBy,direction);
    }
}