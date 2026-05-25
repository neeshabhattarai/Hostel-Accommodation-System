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
        var direction = SortDirection.Desc == request.direction ? "desc" : "asc";
      var (result,total)=  hostel.GetAllHostels(request.search,request.pageNumber, request.pageSize,request.orderBy,direction);
      var response=_mapper.Map<List<ReadHostelDTO>>(result);
      return new PageResult<ReadHostelDTO>(response,total,request.pageSize,request.pageNumber,request.orderBy,direction);
    }
}