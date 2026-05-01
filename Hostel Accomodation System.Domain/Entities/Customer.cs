using System.ComponentModel.DataAnnotations;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Customer
{
    [Key]
    public string Id { get; set; }=Guid.NewGuid().ToString();
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Gender { get; set; }
    public string Address { get; set; }
    public ICollection<Room> rooms { get; set; } = new List<Room>();
}