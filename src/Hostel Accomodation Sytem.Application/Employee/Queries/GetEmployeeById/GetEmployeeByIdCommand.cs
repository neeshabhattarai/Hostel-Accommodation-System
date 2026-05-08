using Hostel_Accomodation_Sytem.Application.Employee.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetEmployeeById;

public class GetEmployeeByIdCommand(string id):IRequest<ReadEmployeeDTO>
{
    public string Id { get; } = id;
}