using System.ComponentModel.DataAnnotations;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Hostel
{
    [Key]
    public string HostelId { get; set; }=Guid.NewGuid().ToString();
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    
}