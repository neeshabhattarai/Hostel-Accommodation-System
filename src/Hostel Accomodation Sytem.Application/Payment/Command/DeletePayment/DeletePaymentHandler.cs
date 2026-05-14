using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;

public class DeletePaymentHandler(IPayment payment):IRequestHandler<DeletePaymentCommand,bool>
{
    public async Task<bool> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
       var payments=await payment.GetPaymentById(request.PaymentId);
       if (payments == null)
       {
           return false;
       }

       await payment.DeletePayment(payments);
       return true;
    }
}