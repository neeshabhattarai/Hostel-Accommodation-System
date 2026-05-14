using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.DeleteTransaction;

public class DeleteTransactionValidation:AbstractValidator<DeleteTransactionCommand>
{
    public DeleteTransactionValidation()
    {
        RuleFor(x=>x.TransactionId).NotNull().NotEmpty().WithMessage("TransactionId is required");
        
    }
}