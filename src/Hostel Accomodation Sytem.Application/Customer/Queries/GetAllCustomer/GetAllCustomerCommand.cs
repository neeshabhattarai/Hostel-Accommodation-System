using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Queries.GetAllCustomer;

public class GetAllCustomerCommand:IRequest<PageResult<ReadCustomerDTO>>
{
    public string? search { get; set; }
    public string? sortBy { get; set; }
    public int pageIndex { get; set; }
    public int pageSize { get; set; }
    public string? direction { get; set; }
}