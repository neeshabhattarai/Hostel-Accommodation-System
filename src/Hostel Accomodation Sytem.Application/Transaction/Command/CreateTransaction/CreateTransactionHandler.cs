using AutoMapper;
using Hostel_Accomodation_System.Domain.Repository;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;

public class CreateTransactionHandler(ITransaction transactionRepo,IMapper mapper):IRequestHandler<CreateTransactionCommand,string>
{
    public async Task<string> Handle(CreateTransactionCommand request, CancellationToken cancellationToken)
    {
        var result=mapper.Map<Hostel_Accomodation_System.Domain.Entities.Transaction>(request);
       var id=await transactionRepo.AddTransaction(result);
       return id;
    }
}