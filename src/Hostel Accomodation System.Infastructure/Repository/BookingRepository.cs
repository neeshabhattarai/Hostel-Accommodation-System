using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class BookingRepository(HostelDb context):IBooking
{
    public (List<Booking>, int count) GetAllBooking(DateTime? search, int pageNumber, int pageSize, string? orderBy, string direction)
    {
      IQueryable<Booking> bookings = context.Bookings
          .Include(x=>x.Room).Include(x=>x.Payments)
          .Where(x=>search==null || x.BookingDate==search  );
      var orderTitle=new Dictionary<string,Expression<Func<Booking, object>>>
      {
          {nameof(Booking.BookingId),x=>x.BookingId},
          {nameof(Booking.BookingDate),x=>x.BookingDate},
          {nameof(Booking.CheckInDate),x=>x.CheckInDate},
          {nameof(Booking.CheckOutDate),x=>x.CheckOutDate},
      };
      var orderby = String.IsNullOrEmpty(orderBy) || !orderTitle.ContainsKey(orderBy) ? "BookingDate" : orderBy;
      bookings=SortDirection.Desc.ToLower()==direction?bookings.OrderByDescending(orderTitle[orderby]) : bookings.OrderBy(orderTitle[orderby]);
      bookings = bookings.Skip((pageNumber - 1) * pageSize).Take(pageSize);
      return (bookings.ToList(), bookings.Count());
    }

    public async Task<Booking?> GetBookingById(string id)
    { 
        var bookings = await context.Bookings.Include(x => x.Room)
            .Include(x => x.Payments).Include(x=>x.Transaction).FirstOrDefaultAsync(z=>z.BookingId==id);
        
            if (bookings == null)
        {
            return null;
        }

        return bookings ;
    }

    public async Task<string> AddBooking(Booking booking)
    {
      await  context.Bookings.AddAsync(booking);
      
      return booking.BookingId;
    }

    public async Task<Booking?> UpdateBooking(Booking booking)
    {
        var result=await GetBookingById(booking.BookingId);
        if (result == null)
        {
            return null;
        }
        result.CheckInDate = booking.CheckInDate;
        result.CheckOutDate = booking.CheckOutDate;
        result.BookingDate = booking.BookingDate;
        context.Bookings.Update(result);
        
        return result;
    }
    public async Task<List<Booking>> GetExpiredConfirmedBookingsAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        return await context.Bookings
            .Where(b =>
                b.BookingStatus == BookingStatus.Confirmed &&
                b.CheckOutDate < today)
            .ToListAsync();
    }
    public async Task<List<Booking>> GetExpiredBookingsPendingAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        var expiredPendingBookings = await context.Bookings
            .Where(b =>
                b.BookingStatus == BookingStatus.Pending &&
                b.CheckInDate < today)
            .ToListAsync();
        return expiredPendingBookings;
    }


    public void DeleteBooking(Booking booking)
    {
        context.Bookings.Remove(booking);
    }
    
    public async Task<List<Booking?>> GetByCustomerId(string customerId)
    {
        var result = await context.Bookings.Include(x => x.Room).Where(x=>x.CustomerId==customerId).ToListAsync();
       return result;
    }
    
    public async Task<List<Booking?>> GetAllBookingForRecommend()
    {
        return await context.Bookings.Include(x=>x.Room).ToListAsync();
    }
    
    
    public async Task CancelBooking(string id)
    {
        var booking = await context.Bookings.FirstOrDefaultAsync(x => x.BookingId == id);
        booking.BookingStatus = BookingStatus.Cancelled;
    }
}