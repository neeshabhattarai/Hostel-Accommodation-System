using FluentValidation;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;

namespace Hostel_Accomodation_Sytem.Application.Booking.Queries.GetAllBooking;

public class GetAllBookingValidation:AbstractValidator<GetAllBookingCommand>
{
    public GetAllBookingValidation()
    {
        RuleFor(x=>x.pageIndex).NotEmpty().WithMessage("PageIndex cannot be empty").GreaterThan(0).WithMessage("PageIndex cannot be negative");
        RuleFor(x=>x.pageSize).NotEmpty().WithMessage("PageSize cannot be empty").GreaterThan(0).WithMessage("PageSize cannot be negative");
    }
}