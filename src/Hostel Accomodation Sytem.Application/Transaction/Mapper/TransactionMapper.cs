using AutoMapper;
using Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;

namespace Hostel_Accomodation_Sytem.Application.Transaction.DTO;

public class TransactionMapper:Profile
{
    public TransactionMapper()
    {
        CreateMap<CreateTransactionCommand, Hostel_Accomodation_System.Domain.Entities.Transaction>();
        CreateMap<Hostel_Accomodation_System.Domain.Entities.Transaction, ReadTransactionDTO>();
    }
}