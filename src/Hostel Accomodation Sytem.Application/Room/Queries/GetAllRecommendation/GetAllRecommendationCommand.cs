
namespace Hostel_Accomodation_System.Application.Booking.Queries.GetAllRecommendation;

public class GetAllRecommendationCommand
{
    
    public string HostelId { get; set; }
    
    public DateTime CheckInDate { get; set; }
    
    public DateTime CheckOutDate { get; set; }
    
    public string PreferredRoomType { get; set; }
    
    public int MaximumBudget { get; set; }
    
    public int NumberOfGuests { get; set; }
}
