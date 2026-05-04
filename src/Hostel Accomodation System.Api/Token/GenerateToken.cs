using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Hostel_Accomodation_System.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Hostel_Accomodation_System.Token;

public interface IGenerateToken
{
    Task<string> Token(User users);
}


public class GenerateToken:IGenerateToken
{
    private readonly UserManager<User> _userManager;
    private readonly IConfiguration _configuration;

    public GenerateToken(UserManager<User> userManager,IConfiguration configuration)
    {
        _userManager = userManager;
        
        _configuration = configuration;
    }

    public async Task<string> Token(User users)
    {
        var claims = new ClaimsIdentity();
        claims.AddClaim(new Claim(ClaimTypes.Email,users.Email));
        claims.AddClaim(new Claim(ClaimTypes.NameIdentifier, users.Id));
        claims.AddClaim(new Claim(ClaimTypes.Name,users.FirstName));
        var claimsDictornary=new Dictionary<string, object>();
        foreach (var key in claims.Claims)
        {
            claimsDictornary.Add(key.Type,key.Value);
        }
        var tokenGenerate = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration.GetValue<string>("JWT:Key"))),
                SecurityAlgorithms.HmacSha256),
            Expires = DateTime.Now.AddMinutes(30),
            Claims = claimsDictornary
        });
        return tokenGenerate;

    }
}