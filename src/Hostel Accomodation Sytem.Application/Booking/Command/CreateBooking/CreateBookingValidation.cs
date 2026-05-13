using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.CreateBooking;

public class CreateBookingValidation:AbstractValidator<CreateBookingCommand>
{
    public CreateBookingValidation()
    {
        RuleFor(x=>x.BookingDate).NotNull().WithMessage("Booking Date is required");
        RuleFor(x=>x.CheckInDate).NotNull().WithMessage("Check-in Date is required");
        RuleFor(x => x.CheckOutDate).NotNull().WithMessage("Check-out Date is required");
    }
}