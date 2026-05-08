using System.Linq.Expressions;
using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Repository;

public class RoomRepository:IRoom
{
    private readonly HostelDb _context;

    public RoomRepository(HostelDb context)
    {
        _context = context;
    }
    public Task<List<Room>> GetAllRooms(int pageIndex, int pageSize, string? search,string? orderBy, string? direction)
    {
        IQueryable<Room> room = _context.Rooms.Include(x => x.Bookings).Include(y => y.Customers);
        if (!string.IsNullOrEmpty(search))
        {
            room.Where(x=>x.Room_Description.ToLower().Contains(search.ToLower()));
        }

        var orderTitle = new Dictionary<string, Expression<Func<Room, object>>>();
        orderTitle.Add(nameof(Room.Room_Description),x=>x.Room_Description);
        orderTitle.Add(nameof(Room.Room_Id),x=>x.Room_Id);
        orderTitle.Add(nameof(Room.Room_Status),x=>x.Room_Status);
        orderTitle.Add(nameof(Room.Room_Price),x=>x.Room_Price);
        if (!string.IsNullOrEmpty(orderBy) || orderTitle.ContainsKey(orderBy) || !string.IsNullOrEmpty(direction))
        {
            room = direction.ToLower() == "asc"
                ? room.OrderBy(orderTitle[orderBy])
                : room.OrderByDescending(orderTitle[orderBy]);
        }

        return room.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
    }

    public async Task<Room?> GetRoomById(int id)
    {
      var room=await  _context.Rooms.Include(x => x.Bookings)
          .Include(y => y.Customers).FirstOrDefaultAsync(x=>x.Room_Id==id);
      if (room == null)
      {
          return null;
      }
      return room;
    }

    public async Task<Room> AddRoom(Room room)
    {
        await _context.Rooms.AddAsync(room);
        await _context.SaveChangesAsync();
        return room;
    }

    public async Task<Room?> UpdateRoom(Room room)
    {
     var rooms=await GetRoomById(room.Room_Id);
     if (rooms == null)
     {
         return null;
     }
     rooms.Room_Description = room.Room_Description;
     rooms.Room_Status = room.Room_Status;
     rooms.Room_Price = room.Room_Price;
     _context.Rooms.Update(rooms);
     await _context.SaveChangesAsync();
     return room;
    }

    public async Task DeleteRoom(Room room)
    {
        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();
    }
}