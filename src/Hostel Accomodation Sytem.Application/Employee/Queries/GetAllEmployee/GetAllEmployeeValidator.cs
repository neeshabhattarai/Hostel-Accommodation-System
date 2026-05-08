using FluentValidation;
using Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;

namespace Hostel_Accomodation_Sytem.Application.Employee.Queries.GetAllEmployee;

public class GetAllEmployeeValidator:AbstractValidator<GetAllEmployeeCommand>
{
    public GetAllEmployeeValidator()
    {
        RuleFor(x=>x.pageIndex).GreaterThan(0).WithMessage("Page Index must be greater than 0");
        RuleFor(x=>x.pageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0");
    }
}