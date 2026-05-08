using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Employee.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetEmployeeById;

public class GetEmployeeByIdHandler(IMapper mapper,IEmployee employeeRepo):IRequestHandler<GetEmployeeByIdCommand,ReadEmployeeDTO>
{
    public async Task<ReadEmployeeDTO> Handle(GetEmployeeByIdCommand request, CancellationToken cancellationToken)
    {
      var employee= await employeeRepo.GetEmployeeById(request.Id);
      var response = mapper.Map<ReadEmployeeDTO>(employee);
      return response;
    }
}