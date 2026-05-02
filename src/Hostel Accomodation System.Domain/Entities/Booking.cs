namespace Hostel_Accomodation_System.Domain.Entities;

public class Booking
{
    public string BookingId { get; set; }=Guid.NewGuid().ToString();
    public string CustomerId { get; set; }
    public Customer Customer { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public ICollection<Room> Rooms { get; set; } = new List<Room>();
    public Transaction Transaction { get; set; }
    public Payments Payments { get; set; }
    public string PaymentId { get; set; }
}