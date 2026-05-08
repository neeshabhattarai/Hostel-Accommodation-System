using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.DeleteEmployee;

public class DeleteEmployeeHandler(IEmployee employeeRepo):IRequestHandler<DeleteEmployeeCommand,bool>
{
    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await employeeRepo.GetEmployeeById(request.Id);
        if (employeeRepo == null)
        {
            return false;
        }
       await employeeRepo.DeleteEmployee(employee);
        return true;
    }
}