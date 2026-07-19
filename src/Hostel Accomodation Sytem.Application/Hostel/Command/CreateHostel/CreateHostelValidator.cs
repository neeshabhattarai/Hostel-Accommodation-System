using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;

public class CreateHostelValidator:AbstractValidator<CreateHostelCommand>
{
    public CreateHostelValidator()
    {
        RuleFor(x=>x.Name).NotEmpty().WithMessage("Name is required").Matches("^[a-zA-Z]{1,20}( [a-zA-Z]{1,20})?$").WithMessage("Invalid name");
        RuleFor(x=>x.Address).NotEmpty().WithMessage("Address is required").Matches("^[A-Za-z ,]{3,}$").WithMessage("Invalid address");
        RuleFor(x=>x.PhoneNumber).NotEmpty().WithMessage("Phone number is required").Matches("^[9]{1}[8,7]{1}[0-9]{8}$").WithMessage("Invalid phone number");
    }
}