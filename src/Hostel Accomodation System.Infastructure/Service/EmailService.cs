using System.Net;
using Hostel_Accomodation_System.Domain.Repository;
using System.Net.Mail;
using Hostel_Accomodation_System.Domain.Service;
using Microsoft.Extensions.Options;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class EmailService:IEmail
{
    private readonly SMTPUser _smtpUser;

    public EmailService(IOptions<SMTPUser> smtpUser)
    {
        _smtpUser = smtpUser.Value;
    }
    public async Task SendVerificationEmailAsync(string email, string body, string subject)
    {
        var smtpClient = new SmtpClient()
        {
            Host = _smtpUser.Host,
            Port = _smtpUser.Port,
            Credentials = new NetworkCredential(_smtpUser.Username, _smtpUser.Password),
            EnableSsl = true
        };
        try
        {
            await smtpClient.SendMailAsync(new MailMessage(_smtpUser.Username,email,subject, body));
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
        
    }
}