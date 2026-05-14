using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.DeleteCustomer;

public class DeleteCustomerByIdCommand(string id):IRequest<bool>
{
    public string customerId = id;
}