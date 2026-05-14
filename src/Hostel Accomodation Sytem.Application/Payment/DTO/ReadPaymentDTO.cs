using Hostel_Accomodation_Sytem.Application.Booking.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Payment.DTO;

public class ReadPaymentDTO
{
    public string PaymentId { get; set; }
    public string CustomerId { get; set; }
    public string BookingId { get; set; }
    public ReadBookingDTO booking { get; set; }
    public int TotalPayments { get; set; }
    public int Room_Price { get; set; }
    public int NoofNights { get; set; }
}