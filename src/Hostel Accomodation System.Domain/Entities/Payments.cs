using System.ComponentModel.DataAnnotations;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Payments
{
    [Key]
    public string PaymentId { get; set; }= Guid.NewGuid().ToString();
    public Customer Customer { get; set; }
    public string CustomerId { get; set; }
    public Booking Booking { get; set; }
    public string BookingId { get; set; }
    public int TotalPayments { get; set; }
    public int Room_Price { get; set; }
    public int NoofNights { get; set; }
    public Transaction Transaction { get; set; }
    
}