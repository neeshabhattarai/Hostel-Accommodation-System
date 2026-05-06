using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;

public class GetAllHostelCommand:IRequest<PageResult<ReadHostelDTO>>
{
    public int _pageNumber{get;set;}
    public int _pageSize{get;set;}
    public string? _search{get;set;}
    public string? _orderBy{get;set;}
    public string? _direction{get;set;}
}