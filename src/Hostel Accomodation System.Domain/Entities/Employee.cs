using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Employee:User
{
    public string Hostel_Id { get; set; }
    public Hostel Hostel { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    
}