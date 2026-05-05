using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.DeleteHostel;

public class DeleteHostelValidator:AbstractValidator<DeleteHostelCommand>
{

    public DeleteHostelValidator()
    {
        RuleFor(x=>x.Id).NotNull().WithMessage("Id is required");
    }
}