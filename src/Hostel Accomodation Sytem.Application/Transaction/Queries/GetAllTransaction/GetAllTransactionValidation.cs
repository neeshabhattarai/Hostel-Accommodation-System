using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetAllTransaction;

public class GetAllTransactionValidation:AbstractValidator<GetAllTransactionCommand>
{
  public GetAllTransactionValidation()
  {
    RuleFor(x=>x.pageIndex).GreaterThan(0).WithMessage("PageIndex must be greater than zero");
    RuleFor(x=>x.pageSize).GreaterThan(0).WithMessage("PageSize must be greater than zero");
  }  
}