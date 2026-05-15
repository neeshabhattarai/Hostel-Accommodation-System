using Hostel_Accomodation_System.Domain.Repository;

namespace Hostel_Accomodation_System.Infastructure;

public interface IUnitofWork
{
    IBooking booking { get; }
    Task SaveChangesAsync();
}