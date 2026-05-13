using System.Data;
using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.UpdateBooking;

public class UpdateBookingValidation:AbstractValidator<UpdateBookingCommand>
{
    public UpdateBookingValidation()
    {
        RuleFor(x=>x.BookingDate).NotNull().WithMessage("Booking Date is required");
        RuleFor(x=>x.CheckInDate).NotNull().WithMessage("Check-in Date is required");
        RuleFor(x=>x.CheckOutDate).NotNull().WithMessage("Checkout Date is required");
    }
}