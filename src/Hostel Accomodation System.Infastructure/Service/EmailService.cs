using System.Net;
using Hostel_Accomodation_System.Domain.Repository;
using System.Net.Mail;
using Hostel_Accomodation_System.Domain.Service;

namespace Hostel_Accomodation_Sytem.Application.Service;

public class EmailService:IEmail
{
    public SMTPUser SmtpUser;
    public async Task SendVerificationEmailAsync(string email, string body, string subject)
    {
        var smtpClient = new SmtpClient(SmtpUser.Host)
        {
            Port = SmtpUser.Port,
            Credentials = new NetworkCredential(SmtpUser.Username, SmtpUser.Password),
            EnableSsl = true
        };
        try
        {
            await smtpClient.SendMailAsync(new MailMessage(email, SmtpUser.Username, body, subject));
        }
        catch (Exception e)
        {
            throw new Exception(e.Message);
        }
        
    }
}