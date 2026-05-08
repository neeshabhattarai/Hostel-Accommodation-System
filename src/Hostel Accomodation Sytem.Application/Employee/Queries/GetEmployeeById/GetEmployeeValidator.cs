using FluentValidation;
using Hostel_Accomodation_Sytem.Application.Employee.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetEmployeeById;

public class GetEmployeeValidator:AbstractValidator<GetEmployeeByIdCommand>
{
    public GetEmployeeValidator()
    {
        RuleFor(x=>x.Id).NotEmpty().WithMessage("Id cannot be empty");
    }
}