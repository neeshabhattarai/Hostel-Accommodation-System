using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;

public class GetAllHostelCommand:IRequest<PageResult<ReadHostelDTO>>
{
    public readonly int _pageNumber;
    public readonly int _pageSize;
    private readonly string _search;
    public readonly string search;

    public GetAllHostelCommand(int pageNumber, int pageSize, string search)
    {
        _pageNumber = pageNumber;
        _pageSize = pageSize;
        _search = search;
    }
}