using System.Text.Json.Serialization;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Customer.Command.UpdateCustomer;

public class UpdateCustomerCommand:IRequest<ReadCustomerDTO?>
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    [JsonIgnore]
    public string Id { get; set; }
}