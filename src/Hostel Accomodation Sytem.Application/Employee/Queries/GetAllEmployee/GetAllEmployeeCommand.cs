using Hostel_Accomodation_Sytem.Application.Employee.Mapper;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetAllEmployee;

public class GetAllEmployeeCommand:IRequest<PageResult<ReadEmployeeDTO>>
{
    public int pageIndex { get; set; }
    public int pageSize { get; set; }
    public string? search { get; set; }
    public string? sortBy { get; set; }
    public string? sortdirection { get; set; }
    
}