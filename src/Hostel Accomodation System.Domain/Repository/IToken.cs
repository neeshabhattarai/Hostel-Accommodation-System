using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IToken
{
    Task SaveToken(string userId, DateTime expires, string Token);
    Task DeleteToken(string tokenId);
    Task<RefreshToken> FindToken(string tokenId);
    Task UpdateToken(RefreshToken token);
    
}