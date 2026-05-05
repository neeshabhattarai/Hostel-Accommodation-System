using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_Sytem.Application.Hostel.DTO;

public class ReadHostelDTO
{
    public string HostelId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
}