using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_Sytem.Application.Employee.Mapper;
using Hostel_Accomodation_Sytem.Application.Room.Mapper;

namespace Hostel_Accomodation_Sytem.Application.Hostel.DTO;

public class ReadHostelDTO
{
    public string HostelId { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string PhoneNumber { get; set; }
    public ICollection<ReadEmployeeDTO> Employees { get; set; }
    public ICollection<ReadRoomDTO> Rooms { get; set; }
}