namespace Hostel_Accomodation_System.Domain.Entities;

public class Transaction
{
    public string TransactionId { get; set; }=Guid.NewGuid().ToString();
    public Customer Customer { get; set; }
    public string CustomerId { get; set; }
    public Booking Booking { get; set; }
    public string BookingId { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    public Payments Payments { get; set; }
    public string PaymentsId { get; set; }
    
}