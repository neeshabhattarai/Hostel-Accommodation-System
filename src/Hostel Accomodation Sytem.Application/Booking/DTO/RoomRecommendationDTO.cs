namespace Hostel_Accomodation_Sytem.Application.Room.Mapper;

public class RoomRecommendationDto
{
    public ReadRoomDTO Room{ get; set; } = null!;
    public int MatchPercentage { get; set; }
}

