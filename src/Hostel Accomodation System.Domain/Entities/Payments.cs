using System.ComponentModel.DataAnnotations;
using Hostel_Accomodation_System.Domain.Constant;

namespace Hostel_Accomodation_System.Domain.Entities;

public class Payments
{
    [Key]
    public string PaymentId { get; set; }= Guid.NewGuid().ToString();
    public Customer Customer { get; set; }
    public string CustomerId { get; set; }
    public Booking Booking { get; set; }
    public string BookingId { get; set; }
    public string? StripePaymentIntentId { get; set; }

    public PaymentStatus PaymentStatus { get; set; }
    public string NoofNights { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }

    public Transaction? Transaction { get; set; }
    
}