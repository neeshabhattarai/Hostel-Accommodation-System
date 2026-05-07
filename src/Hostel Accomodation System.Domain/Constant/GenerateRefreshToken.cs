using System.Security.Cryptography;

namespace Hostel_Accomodation_System.Token;

public class GenerateRefreshToken
{
    public string GenerateToken()
    {
        var token = new byte[64];
        using var random = RandomNumberGenerator.Create(); 
        random.GetBytes(token);
       return Convert.ToBase64String(bytes: token);
    }
}