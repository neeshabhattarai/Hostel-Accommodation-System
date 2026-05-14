using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetAllTransaction;

public class GetAllTransactionCommand:IRequest<PageResult<ReadTransactionDTO>>
{
    public string? search { get; set; }
    public string? sortBy { get; set; }
    public int pageIndex { get; set; }
    public int pageSize { get; set; }
    public string? direction { get; set; }
}