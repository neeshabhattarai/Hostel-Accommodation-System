using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Customer.Queries.GetCustomerById;

public class GetCustomerByIdValidation:AbstractValidator<GetCustomerByIdCommand>
{
    public GetCustomerByIdValidation()
    {
        RuleFor(c => c.Id).NotNull().WithMessage("Id cannot be empty");
    }
}