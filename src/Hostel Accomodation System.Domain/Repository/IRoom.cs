using Hostel_Accomodation_System.Domain.Entities;

namespace Hostel_Accomodation_System.Domain.Repository;

public interface IRoom
{
    Task<List<Room>> GetAllRooms(int pageIndex, int pageSize, string search, string orderBy, string? direction);
    Task<List<Room>> GetAllRooms();
    Task<Room?> GetRoomById(int id);
    Task<Room> AddRoom(Room room);
    Task<Room?> UpdateRoom(Room room);
    void DeleteRoom(Room room);
    
    
    Task<List<Room?>> GetAllRoomtoReccomend();
}