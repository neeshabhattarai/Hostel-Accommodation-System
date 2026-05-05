using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IHostel
{
    Task<List<Hostel>> GetAllHostels();
    Task<Hostel> GetHostel(string id);
    Task<Hostel> AddHostel(Hostel hostel);
    Task<Hostel> UpdateHostel(Hostel hostel);
    Task<Hostel> DeleteHostel(Hostel hostel);
}