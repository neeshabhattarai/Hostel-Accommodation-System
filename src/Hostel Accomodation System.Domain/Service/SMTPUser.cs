using Microsoft.Extensions.Options;

namespace Hostel_Accomodation_System.Domain.Service;

public class SMTPUser
{
    public int Port { get; set; }
    public string Username { get; set; }
    public string Password { get; set; }
    public string Host { get; set; }
}