using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.DeleteTransaction;

public class DeleteTransactionHandler(ITransaction transactionRepo):IRequestHandler<DeleteTransactionCommand,bool>
{
    public async Task<bool> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction=await transactionRepo.GetTransactionById(request.TransactionId);
        if (transaction == null)
        {
            return false;
        }

       await transactionRepo.DeleteTransaction(transaction);
       return true;
    }
}