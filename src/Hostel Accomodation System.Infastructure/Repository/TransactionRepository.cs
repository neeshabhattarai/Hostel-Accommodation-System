using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class TransactionRepository(HostelDb context):ITransaction
{
    public (List<Transaction>, int count) GetAllTransaction(string? search, int pageNumber, int pageSize, string? orderBy, string direction)
    {
        IQueryable<Transaction> transactions = context.Transactions.
            Include(x => x.Booking)
            .Include(x => x.Employees).Include(y => y.Payment)
            .Where(x=>x.Remarks==search || search==null || x.TransactionId==search);
        var OrderTitle=new Dictionary<string, Expression<Func<Transaction, object>>>
        {
            {nameof(Domain.Entities.Transaction.TransactionId),(x=>x.TransactionId)},
            {nameof(Domain.Entities.Transaction.Remarks),(x=>x.Remarks)},
        };
        var sortBy=orderBy==null?"TransactionId":orderBy;
        transactions=direction==SortDirection.Desc.ToLower()?transactions.OrderByDescending(OrderTitle[sortBy]):transactions.OrderBy(OrderTitle[sortBy]);
        transactions.Skip((pageNumber - 1) * pageSize).Take(pageSize);
        return (transactions.ToList(), transactions.Count());
    }

    public async Task<Transaction?> GetTransactionById(string id)
    {
        var  transaction =await context.Transactions.FirstOrDefaultAsync(y=>y.TransactionId == id);
        return transaction;
    }

    public async Task<string> AddTransaction(Transaction transaction)
    {
        try
        {
            await context.Transactions.AddAsync(transaction);
        
            return transaction.TransactionId;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
       
    }


    public void DeleteTransaction(Transaction transaction)
    {
        context.Transactions.Remove(transaction);
        
    }
}