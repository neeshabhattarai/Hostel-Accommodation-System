using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetHostelById;

public class GetHostelByIdValidator:AbstractValidator<GetHostelByIdCommand>
{
    public GetHostelByIdValidator()
    {
        RuleFor(request => request.Id).NotEmpty().WithMessage("Id cannot be empty");
    }
}