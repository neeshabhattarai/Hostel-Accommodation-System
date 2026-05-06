using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Room.Queries.GetRoomById;

public class GetRoomByIdValidator:AbstractValidator<GetRoomByIdCommand>
{
    public GetRoomByIdValidator()
    {
        RuleFor(r=>r.Id).NotEmpty().WithMessage("Id cannot be empty");
    }
}