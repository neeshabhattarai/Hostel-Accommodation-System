using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;

public class CreateRoomValidator:AbstractValidator<CreateRoomCommand>
{
  public string[] roomStatus = ["Full".ToLower(), "Open".ToLower(), "Close".ToLower()];
  public CreateRoomValidator()
  {
    RuleFor(x=>x.Room_Status).NotNull().WithMessage("Room Status is required");
    RuleFor(x => x.Room_Description).NotNull().WithMessage("Room Description is required");
    RuleFor(x => x.Room_Price).NotNull().WithMessage("Room Price is required").GreaterThanOrEqualTo(1).WithMessage("Room Price is required");
    RuleFor(x=>x.Room_Status).NotNull().WithMessage("Room Status is required").Must(x=>roomStatus.Contains(x.ToLower())).WithMessage("Room Status is required");
  }  
}