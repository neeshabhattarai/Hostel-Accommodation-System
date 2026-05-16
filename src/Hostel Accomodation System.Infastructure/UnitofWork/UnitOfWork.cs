using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore.Storage;

namespace Hostel_Accomodation_System.Infastructure;

public class UnitOfWork:IUnitofWork
{
    private HostelDb _hostelDb;
    public IBooking Booking { get; }
    public IPayment Payment { get; }
    public IRoom Room { get; }
    public IHostel Hostel { get; }
    public ITransaction Transaction { get; }
    public IEmployee Employee { get; }
    private IDbContextTransaction? _transaction;
    public UnitOfWork(HostelDb hostelDb,IBooking booking,IHostel hostel,IRoom room,ITransaction transaction, IPayment payment,IEmployee employee)
    {
        _hostelDb = hostelDb;
        this.Booking = booking;
        this.Payment = payment;
        Employee = employee;
        this.Room = room;
        this.Hostel = hostel;
        this.Transaction = transaction;
    }
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken=default)
    {
      return await _hostelDb.SaveChangesAsync(cancellationToken);  
    }

    public async Task BeginTransaction(CancellationToken cancellationToken)
    {
        _transaction =await _hostelDb.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransaction(CancellationToken cancellationToken)
    {
        if (_transaction != null)
        {
          await  _transaction.CommitAsync(cancellationToken);
          await _transaction.DisposeAsync();
          _transaction = null;
        }
    }

    public async Task RollbackTransaction(CancellationToken cancellationToken)
    {
        if (_transaction != null)
        { 
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    async ValueTask  IAsyncDisposable.DisposeAsync()
    {
        if (_transaction!=null)
        {
            await _transaction.DisposeAsync();
        }
         await _hostelDb.DisposeAsync();
    }
}