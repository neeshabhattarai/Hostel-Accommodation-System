using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class PaymentRepository(HostelDb context):IPayment
{
    public async Task<(List<Payments>,int)> GetAllPayments(string? search, int pageNumber, int pageSize, string? orderBy, string direction)
    {
       IQueryable<Payments> payments= context.Payments.Include(x => x.Transaction).
           Include(x => x.Booking).Where(x =>
             search == null || x.Room_Price == int.Parse(search) || x.NoofNights == int.Parse(search));
       var orderTitle=new Dictionary<string,Expression<Func<Payments, object>>>
       {
           {nameof(Payments.Room_Price),p => p.Room_Price},
           {nameof(Payments.PaymentId),p => p.PaymentId},
           {nameof(Payments.NoofNights),p => p.NoofNights},
       };
       var sortBy = orderBy == null ? "PaymentId" : orderBy;
       if (orderBy!=null&&!orderTitle.ContainsKey(orderBy))
       {
        throw new ArgumentException($"{nameof(orderTitle)} does not exist");   
       }
      
       payments=direction==SortDirection.Desc.ToLower()?payments.OrderByDescending(orderTitle[sortBy]):payments.OrderBy(orderTitle[sortBy]);
       Console.Write(payments.ToList());
       return (payments.ToList(), payments.Count());
    }

    public async Task<Payments?> GetPaymentById(string id)
    {
       var payments= await context.Payments
           .Include(x=>x.Booking)
           .FirstOrDefaultAsync(x=>x.PaymentId == id);
       return payments;
    }

    public async Task<string> AddPayment(Payments transaction)
    {
        await context.Payments.AddAsync(transaction);
        await context.SaveChangesAsync();
        return transaction.PaymentId;
    }

    public async Task DeletePayment(Payments payments)
    {
         context.Payments.Remove(payments);
         await context.SaveChangesAsync();
    }
}