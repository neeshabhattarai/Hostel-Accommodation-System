namespace Hostel_Accomodation_System.Domain.Repository;

public interface IEmail
{
    Task SendVerificationEmailAsync(string email,string body,string subject);
}