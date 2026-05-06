using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;

public class UpdateRoomValidator:AbstractValidator<UpdateRoomCommand>
{
    public UpdateRoomValidator()
    {
        RuleFor(x=>x.Room_Description).NotNull().WithMessage("Room Description is required");
        RuleFor(y=>y.Room_Price).NotNull().WithMessage("Room Price is required").GreaterThanOrEqualTo(1).WithMessage("Room Price cannot be zero and negative");
    }
}