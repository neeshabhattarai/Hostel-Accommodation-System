using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Booking.Mapper;
using Hostel_Accomodation_Sytem.Application.Customer.DTO;
using Hostel_Accomodation_Sytem.Application.Hostel.DTO;

namespace Hostel_Accomodation_Sytem.Application.Room.Mapper;

public class ReadRoomDTO
{
    public string Room_Id { get; set; }=Guid.NewGuid().ToString();
    public string Room_Description { get; set; }
    public string Status {get;set;}
    public string HostelName { get; set; }
    public string HostelAddress { get; set; }
    public string HostelId { get; set; }
    public int Room_Price { get; set; }
    public List<string> Room_Image { get; set; }
    public int Capacity { get; set; }
    
    public int CurrentOccupancy { get; set; }
    
    public string RoomType { get; set; } // Single, Double, Triple
    
    public int Floor { get; set; }
    
    public List<ReadCustomerDTO> Customers { get; set; } 
    public List<ReadBookingDTO?> Bookings { get; set; } 
}