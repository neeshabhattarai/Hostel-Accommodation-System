using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetBookingById;

public class GetBookingByIdValidation:AbstractValidator<GetBookingByIdCommand>
{
    public GetBookingByIdValidation()
    {
        RuleFor(v => v.Id).NotEmpty().WithMessage("Id cannot be empty");
    }
}