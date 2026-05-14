using AutoMapper;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;

public class CreatePaymentHandler(IPayment paymentRepo,IMapper mapper):IRequestHandler<CreatePaymentCommand,string>
{
    public async Task<string> Handle(CreatePaymentCommand request, CancellationToken cancellationToken)
    {
        var result = mapper.Map<Payments>(request);
        var id = await paymentRepo.AddPayment(result);
        return id;
    }
}