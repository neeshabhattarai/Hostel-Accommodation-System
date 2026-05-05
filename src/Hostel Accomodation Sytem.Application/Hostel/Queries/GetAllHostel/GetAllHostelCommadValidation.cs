using FluentValidation;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Queries.GetAllHostel;

public class GetAllHostelCommadValidation:AbstractValidator<GetAllHostelCommand>
{
 public GetAllHostelCommadValidation()
 {
  RuleFor(command => command._pageSize).NotNull().WithMessage("Page Size must be given").GreaterThanOrEqualTo(1).WithMessage("Page Size must be greater than or equal to 1");
  RuleFor(command=>command._pageNumber).NotNull().WithMessage("Page Number must not be null or empty").GreaterThanOrEqualTo(1).WithMessage("Page Number must be greater than or equal to 1");
 }   
}