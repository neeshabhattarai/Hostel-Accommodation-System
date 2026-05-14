using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;

public class CreateTransactionValidation:AbstractValidator<CreateTransactionCommand>
{
    public CreateTransactionValidation()
    {
        RuleFor(c=>c.PaymentId).NotNull().WithMessage("PaymentsId is required");
    }
}