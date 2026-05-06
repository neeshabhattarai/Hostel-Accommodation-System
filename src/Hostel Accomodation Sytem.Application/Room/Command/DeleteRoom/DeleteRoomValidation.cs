using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.DeleteRoom;

public class DeleteRoomValidation:AbstractValidator<DeleteRoomCommand>
{
    public DeleteRoomValidation()
    {
     RuleFor(x => x.Id).NotEmpty().WithMessage("Id cannot be empty");   
    }
}