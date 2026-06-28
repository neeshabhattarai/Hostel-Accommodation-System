using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Customer:User
{
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}