using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface ITransaction
{
    (List<Transaction>, int count) GetAllTransaction(string? search, int pageNumber, int pageSize, string? orderBy,
        string direction);
    Task<Transaction?> GetTransactionById(string id);
    Task<string> AddTransaction(Transaction transaction);
    Task DeleteTransaction(Transaction transaction);
}