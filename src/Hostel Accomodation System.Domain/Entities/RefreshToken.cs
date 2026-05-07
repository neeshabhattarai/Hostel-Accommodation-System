using System.ComponentModel.DataAnnotations;

namespace Hostel_Accomodation_System.Domain.Entities;

public class RefreshToken
{
    [Key]
    public int Id { get; set; }
    public string UserId { get; set; }
    public string Token { get; set; }
    public DateTime Expires { get; set; }
    public bool IsRevoked { get; set; }
    public bool IsUsed { get; set; }
    
}