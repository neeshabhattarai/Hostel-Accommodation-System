using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdValidation:AbstractValidator<GetTransactionByIdCommand>
{
    public GetTransactionByIdValidation()
    {
        RuleFor(x=>x.TransactionId).NotNull().NotEmpty().WithMessage("TransactionId is required");
    }
}