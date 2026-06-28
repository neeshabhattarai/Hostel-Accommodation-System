using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.UpdateRoom;

public class UpdateRoomCommand:IRequest<ReadRoomDTO>
{
  public int Room_Id { get; set; }
  public string Room_Description { get; set; }
  public int Room_Price { get; set; }
  public int Capacity { get; set; }
  
  public int CurrentOccupancy { get; set; }
  
  public string RoomType { get; set; } // Single, Double, Triple
  
  public int Floor { get; set; }
}