using System.ComponentModel.DataAnnotations.Schema;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;
using MediatR;
using Microsoft.AspNetCore.Http;

namespace Hostel_Accomodation_Sytem.Application.Room.Command.CreateRoom;

public class CreateRoomCommand:IRequest<ReadRoomDTO>
{
    public string Room_Description { get; set; }
    public string Room_Status { get; set; }
    public string HostelId { get; set; }
    public int Room_Price { get; set; }
    public List<IFormFile> Room_ImageFile { get; set; }
    
    public int Capacity { get; set; }
    
    public int CurrentOccupancy { get; set; }
    
    public string RoomType { get; set; } // Single, Double, Triple
    
    public int Floor { get; set; }
    
}