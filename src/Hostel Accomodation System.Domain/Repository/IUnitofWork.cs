using Hostel_Accomodation_System.Domain.Repository;

namespace Hostel_Accomodation_System.Infastructure;

public interface IUnitofWork:IAsyncDisposable
{
    IBooking Booking { get; }
    IPayment Payment { get; }
    IRoom Room { get; }
    IHostel Hostel { get; }
    ITransaction Transaction { get;  }
    IEmployee Employee { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    
    Task BeginTransaction(CancellationToken cancellationToken);
    Task CommitTransaction(CancellationToken cancellationToken);
    Task RollbackTransaction(CancellationToken cancellationToken);
}