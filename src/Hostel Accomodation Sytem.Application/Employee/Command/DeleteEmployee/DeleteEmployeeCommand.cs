using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.DeleteEmployee;

public class DeleteEmployeeCommand(string id):IRequest<bool>
{
  public string Id { get; set; } = id;
}