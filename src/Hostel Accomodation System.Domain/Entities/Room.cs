using System.ComponentModel.DataAnnotations;
using Hostel_Accomodation_System.Domain.Constant;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Room
{
    [Key]
    public int Room_Id { get; set; }=new Random().Next(0,1000);
    public string Room_Description { get; set; }
    public string Room_Image { get; set; }
    public Status Room_Status { get; set; } = Status.Open;
    public string HostelId { get; set; }
    public Hostel Hostel { get; set; }
    public int Room_Price { get; set; }
    public ICollection<Customer> Customers { get; set; } = new List<Customer>();
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
   
}
