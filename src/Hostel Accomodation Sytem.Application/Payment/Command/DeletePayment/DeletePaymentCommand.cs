using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.DeletePayment;

public class DeletePaymentCommand(string id):IRequest<bool>
{
    public string PaymentId = id;
}