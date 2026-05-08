using System.Text.Json.Serialization;
using Hostel_Accomodation_System.Domain.Entities;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Employee.Command.CreateEmployee;

public class CreateEmployeeCommand:IRequest<string>
{
    public string HostelId{get; set;}
    [JsonIgnore]
    public User? user{get; set;}
    public string Email{get; set;}
}