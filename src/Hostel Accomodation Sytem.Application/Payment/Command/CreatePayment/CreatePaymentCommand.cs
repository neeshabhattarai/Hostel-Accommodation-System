using System.Text.Json.Serialization;
using Hostel_Accomodation_System.Domain.Entities;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Payment.Command.CreatePayment;

public class CreatePaymentCommand:IRequest<string>
{
    public string CustomerEmail { get; set; }
    [JsonIgnore]
    public string? CustomerId { get; set; }
    public string BookingId { get; set; }
    public int TotalPayments { get; set; }
    public int Room_Price { get; set; }
    public int NoofNights { get; set; }
}