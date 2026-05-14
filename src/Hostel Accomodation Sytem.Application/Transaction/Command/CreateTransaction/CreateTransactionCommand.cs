using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Transaction.Command.CreateTransaction;

public class CreateTransactionCommand:IRequest<string>
{
    public string CustomerEmail { get; set; }
    [JsonIgnore]
    public string? CustomerId { get; set; }
    public string BookingId { get; set; }
    public string PaymentId { get; set; }
    public string Remarks { get; set; }
}