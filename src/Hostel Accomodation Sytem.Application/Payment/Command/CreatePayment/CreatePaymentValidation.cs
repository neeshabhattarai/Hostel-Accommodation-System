using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;

public class CreatePaymentValidation:AbstractValidator<CreatePaymentCommand>
{
  public CreatePaymentValidation()
  {
    RuleFor(x=>x.NoofNights).GreaterThan(0).WithMessage("No of nights must be greater than 0");
    RuleFor(x=>x.Room_Price).GreaterThan(0).WithMessage("Room price must be greater than 0");
    RuleFor(x=>x.TotalPayments).GreaterThan(0).WithMessage("TotalPayments must be greater than 0");
  }  
}