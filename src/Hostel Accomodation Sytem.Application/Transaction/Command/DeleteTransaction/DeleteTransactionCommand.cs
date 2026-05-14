using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.DeleteTransaction;

public class DeleteTransactionCommand(string id):IRequest<bool>
{
    public string TransactionId = id;
}