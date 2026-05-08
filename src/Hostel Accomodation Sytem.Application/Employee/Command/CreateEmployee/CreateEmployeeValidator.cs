using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;

public class CreateEmployeeValidator:AbstractValidator<CreateEmployeeCommand>
{
    
    public CreateEmployeeValidator()
    {
       RuleFor(x=>x.HostelId).NotNull().WithMessage("HostelId is required");
       RuleFor(x=>x.Email).NotNull().WithMessage("Email is required");
    }
}