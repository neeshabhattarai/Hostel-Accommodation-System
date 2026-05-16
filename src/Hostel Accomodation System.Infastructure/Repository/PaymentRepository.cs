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
             search == null );
       var orderTitle=new Dictionary<string,Expression<Func<Payments, object>>>
       {
           
           {nameof(Payments.PaymentId),p => p.PaymentId},
           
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

    

    public async Task<Payments?> GetPaymentByBookingId(string bookingId)
    {
       var payment=await context.Payments.FirstOrDefaultAsync(p => p.BookingId == bookingId);
       return payment;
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
        
        return transaction.PaymentId;
    }

    public void DeletePayment(Payments payments)
    {
         context.Payments.Remove(payments);
        
    }
}