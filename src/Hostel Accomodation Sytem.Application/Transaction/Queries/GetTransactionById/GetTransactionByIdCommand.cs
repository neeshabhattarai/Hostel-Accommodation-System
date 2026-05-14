using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdCommand(string id):IRequest<ReadTransactionDTO?>
{
    public string TransactionId = id;
}