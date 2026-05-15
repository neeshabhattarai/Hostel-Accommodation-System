using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;

namespace Hostel_Accomodation_System.Infastructure;

public class UnitofWork:IUnitofWork
{
    private HostelDb _hostelDb;
    public IBooking booking { get; }

    public UnitofWork(HostelDb hostelDb,IBooking booking)
    {
        _hostelDb = hostelDb;
        this.booking = booking;
    }

 

    public Task SaveChangesAsync()
    {
      return _hostelDb.SaveChangesAsync();  
    }
}