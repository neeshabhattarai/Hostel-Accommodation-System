using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.DeleteCustomer;

public class DeleteCustomerValidation:AbstractValidator<DeleteCustomerByIdCommand>
{
    public DeleteCustomerValidation()
    {
        RuleFor(c => c.customerId).NotEmpty().WithMessage("Customer Id is required");
    }
}