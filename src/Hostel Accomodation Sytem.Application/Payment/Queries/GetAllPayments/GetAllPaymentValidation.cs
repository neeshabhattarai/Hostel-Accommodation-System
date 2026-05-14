using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Payment.Queries.GetAllPayments;

public class GetAllPaymentValidation:AbstractValidator<GetAllPaymentCommand>
{
 public GetAllPaymentValidation()
 {
  RuleFor(x=>x.pageIndex).GreaterThan(0).WithMessage("PageIndex cannot be negative");
  RuleFor(x=>x.pageSize).GreaterThan(0).WithMessage("PageSize cannot be negative");
 }   
}