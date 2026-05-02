using Microsoft.AspNetCore.Identity;

namespace Hostel_Accomodation_System.Domain.Entities;

public class User:IdentityUser
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Gender { get; set; }
    public string Address { get; set; }
    
}