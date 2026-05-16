using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.DeleteTransaction;

public class DeleteTransactionHandler(IUnitofWork unitofWork):IRequestHandler<DeleteTransactionCommand,bool>
{
    public async Task<bool> Handle(DeleteTransactionCommand request, CancellationToken cancellationToken)
    {
        var transaction=await unitofWork.Transaction.GetTransactionById(request.TransactionId);
        if (transaction == null)
        {
            return false;
        }

        unitofWork.Transaction.DeleteTransaction(transaction);
       await unitofWork.SaveChangesAsync(CancellationToken.None);
       return true;
    }
}