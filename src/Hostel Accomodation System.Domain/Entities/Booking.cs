using Hostel_Accomodation_System.Domain.Constant;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Booking
{
    public string BookingId { get; set; } = Guid.NewGuid().ToString();
    
    public string CustomerId { get; set; }
    public Customer Customer { get; set; }
    
    public int RoomId { get; set; }
    public Room Room { get; set; }
    
    public DateTime BookingDate { get; set; } = DateTime.UtcNow;
    
    public DateTime CheckInDate { get; set; }
    
    public DateTime CheckOutDate { get; set; }
    
    // Smart Allocation Fields
    public string PreferredRoomType { get; set; } = string.Empty;
    public int NumberOfGuests { get; set; }
    public int MaximumBudget { get; set; }
    
    // Payment
    public int RoomPrice { get; set; }
    public int NoofNights { get; set; }
    public int TotalPayments { get; set; }
    
    public Payments Payments { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    
    // Booking
    public BookingStatus BookingStatus { get; set; }
    
    public Transaction Transaction { get; set; }
}