using System.Data;
using FluentValidation;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;

public class UpdateHostelValidator:AbstractValidator<UpdateHostelCommand>
{
    public UpdateHostelValidator()
    {
        // RuleFor(x => x.HostelId).NotEmpty().WithMessage("HostelId is required");
    }
}