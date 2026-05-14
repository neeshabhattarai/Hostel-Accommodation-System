using Hostel_Accomodation_Sytem.Application.Payment.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Queries.GetPaymentById;

public class GetPaymentByIdCommand(string id):IRequest<ReadPaymentDTO?>
{
    public string Id = id;
}