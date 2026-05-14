using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Payment.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Queries.GetPaymentById;

public class GetPaymentByIdHandler(IPayment paymentRepo,IMapper mapper):IRequestHandler<GetPaymentByIdCommand,ReadPaymentDTO?>
{
    public async Task<ReadPaymentDTO?> Handle(GetPaymentByIdCommand request, CancellationToken cancellationToken)
    {
      var result= await paymentRepo.GetPaymentById(request.Id);
      if (result == null)
      {
          return null;
      }
      return mapper.Map<ReadPaymentDTO>(result);
    }
}