using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Queries.GetCustomerById;

public class GetCustomerByIdCommand(string id):IRequest<ReadCustomerDTO?>
{
    public string Id = id;
}