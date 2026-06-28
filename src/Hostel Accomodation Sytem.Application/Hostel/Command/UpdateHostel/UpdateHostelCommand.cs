using System.Text.Json.Serialization;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Hostel.Command.UpdateHostel;

public class UpdateHostelCommand:IRequest<ReadHostelDTO?>
{
    [JsonIgnore]
    public string? HostelId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
}