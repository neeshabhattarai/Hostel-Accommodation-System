using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.CreateCustomer;

public class CreateCustomerCommand:IRequest<string>
{
    public int RoomId { get; set; }
    public string TransactionId { get; set; }
}