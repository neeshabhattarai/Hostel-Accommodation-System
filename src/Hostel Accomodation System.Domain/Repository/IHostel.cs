using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IHostel
{
    (List<Hostel>, int count) GetAllHostels(string? search, int pageNumber, int pageSize,string orderBy,string direction);
    Task<Hostel> GetHostelById(string id);
    Task<Hostel> AddHostel(Hostel hostel);
    Task<Hostel?> UpdateHostel(Hostel hostel);
    void DeleteHostel(Hostel hostel);
}