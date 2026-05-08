using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.DeleteEmployee;

public class DeleteEmployeeValidator:AbstractValidator<DeleteEmployeeCommand>
{
    public DeleteEmployeeValidator()
    {
        RuleFor(x=>x.Id).NotNull().WithMessage("Id is required");
    }
}