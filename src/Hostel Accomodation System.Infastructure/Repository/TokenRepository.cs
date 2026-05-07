using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class TokenRepository(HostelDb _context): IToken
{
    public async Task SaveToken(string userId, DateTime expires, string Token)
    {
        var token = new RefreshToken
        {
            Expires = expires,
            UserId = userId,
            Token = Token,
            IsUsed = false,
            IsRevoked = false
        };
      await  _context.RefreshTokens.AddAsync(token);
      await _context.SaveChangesAsync();
    }
    

    public async Task DeleteToken(string tokenId)
    {
      var token=await FindToken(tokenId);
       _context.RefreshTokens.Remove(token);
    }

    public async Task<RefreshToken> FindToken(string tokenId)
    {
      var token= await _context.RefreshTokens.FirstOrDefaultAsync(x => x.Token == tokenId);
      return token;
    }

    public Task UpdateToken(RefreshToken token)
    {
        token.IsUsed=true;
        _context.RefreshTokens.Update(token);
        return _context.SaveChangesAsync();
    }
}