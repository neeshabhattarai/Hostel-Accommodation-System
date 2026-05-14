using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using Hostel_Accomodation_Sytem.Application.Transaction.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Queries.GetTransactionById;

public class GetTransactionByIdHandler(ITransaction transactionRepo,IMapper mapper):IRequestHandler<GetTransactionByIdCommand,ReadTransactionDTO?>
{
    public async Task<ReadTransactionDTO?> Handle(GetTransactionByIdCommand request, CancellationToken cancellationToken)
    {
      var result= await transactionRepo.GetTransactionById(request.TransactionId);
      if (result == null)
      {
          return null;
      }
      return mapper.Map<ReadTransactionDTO>(result);
    }
}