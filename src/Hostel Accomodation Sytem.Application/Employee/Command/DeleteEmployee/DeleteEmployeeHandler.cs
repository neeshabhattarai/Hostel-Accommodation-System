using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.DeleteEmployee;

public class DeleteEmployeeHandler(IUnitofWork unitofWork):IRequestHandler<DeleteEmployeeCommand,bool>
{
    public async Task<bool> Handle(DeleteEmployeeCommand request, CancellationToken cancellationToken)
    {
        var employee = await unitofWork.Employee.GetEmployeeById(request.Id);
        if (unitofWork.Employee == null)
        {
            return false;
        }
        unitofWork.Employee.DeleteEmployee(employee);
        await unitofWork.SaveChangesAsync(CancellationToken.None);
        return true;
    }
}