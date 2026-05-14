using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;

public class DeletePaymentValidation:AbstractValidator<DeletePaymentCommand>
{
    public DeletePaymentValidation()
    {
        RuleFor(x => x.PaymentId).NotEmpty().WithMessage("PaymentId is required");
    }
}