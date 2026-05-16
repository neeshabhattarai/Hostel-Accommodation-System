using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;

public class DeletePaymentHandler(IUnitofWork unitofWork):IRequestHandler<DeletePaymentCommand,bool>
{
    public async Task<bool> Handle(DeletePaymentCommand request, CancellationToken cancellationToken)
    {
       var payments=await unitofWork.Payment.GetPaymentById(request.PaymentId);
       if (payments == null)
       {
           return false;
       }

        unitofWork.Payment.DeletePayment(payments);
        await unitofWork.SaveChangesAsync(CancellationToken.None);
       return true;
    }
}