using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;

public class GetAllHostelCommand:IRequest<PageResult<ReadHostelDTO>>
{
    public int pageNumber{get;set;}
    public int pageSize{get;set;}
    public string? search{get;set;}
    public string? orderBy{get;set;}
    public string? direction{get;set;}
}