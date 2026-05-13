using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Booking.Command.DeleteBooking;

public class DeleteBookingValidation:AbstractValidator<DeleteBookingCommand>
{
 public DeleteBookingValidation()
 {
  RuleFor(x => x.BookingId).NotNull().WithMessage("Booking Id is required");
 }   
}