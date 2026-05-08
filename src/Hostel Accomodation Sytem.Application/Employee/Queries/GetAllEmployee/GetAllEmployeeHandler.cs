using AutoMapper;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Employee.Mapper;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;


namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetAllEmployee;

public class GetAllEmployeeHandler(IEmployee employeeRepo,IMapper mapper):IRequestHandler<GetAllEmployeeCommand,PageResult<ReadEmployeeDTO>>
{
    public async Task<PageResult<ReadEmployeeDTO>> Handle(GetAllEmployeeCommand request, CancellationToken cancellationToken)
    {
        var sortDirection=request.sortdirection== null?SortDirection.Asc.ToLower():SortDirection.Asc.ToLower()==request.sortdirection?"asc":"desc";
       var (list,count)=await employeeRepo.GetAllEmployee(request.pageIndex, request.pageSize, request.search, request.sortBy,
            sortDirection);
       var response=mapper.Map<List<ReadEmployeeDTO>>(list);
       return new PageResult<ReadEmployeeDTO>(response,count,request.pageIndex,request.pageSize,request.sortBy,request.sortdirection);
    }
}