using Microsoft.AspNetCore.Identity;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Employee:IdentityUser
{
    public string EmployeeId { get; set; }=Guid.NewGuid().ToString();
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Address { get; set; }
    public string City { get; set; }
    public string PhoneNumber { get; set; }
    public string Gender { get; set; }
    public string Email { get; set; }
    public string Hostel_Id { get; set; }
    public Hostel Hostel { get; set; }
    
    
}