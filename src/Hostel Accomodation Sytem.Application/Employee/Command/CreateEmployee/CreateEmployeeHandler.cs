using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;

public class CreateEmployeeHandler(IEmployee employeeRepo,IMapper mapper):IRequestHandler<CreateEmployeeCommand,string>
{
    public async Task<string> Handle(CreateEmployeeCommand request, CancellationToken cancellationToken)
    {
        var user = request.user;
        var employee = new Hostel_Accomodation_System.Domain.Entities.Employee
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Gender = user.Gender,
            HostelId = request.HostelId,
            UserName = user.UserName,
            Address = user.Address,
            PhoneNumber = user.PhoneNumber,
        };
      var response=await  employeeRepo.CreateEmployee(employee);
      return response;
    }
}