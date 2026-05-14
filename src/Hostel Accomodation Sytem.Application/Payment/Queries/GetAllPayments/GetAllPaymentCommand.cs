using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Payment.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Queries.GetAllPayments;

public class GetAllPaymentCommand:IRequest<PageResult<ReadPaymentDTO>>
{
    public string? search { get; set; }
    public int pageIndex { get; set; }
    public int pageSize { get; set; }
    public string? orderBy { get; set; }
    public string? sortDirection { get; set; }
    
}