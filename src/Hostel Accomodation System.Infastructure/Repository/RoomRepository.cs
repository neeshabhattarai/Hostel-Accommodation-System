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
        IQueryable<Room> room = _context.Rooms.Include(x => x.Bookings).Include(x=>x.Hostel).Include(y => y.Customers);
        if (!string.IsNullOrEmpty(search))
        {
            room.Where(x=>x.Room_Description.ToLower().Contains(search.ToLower()));
        }

        var orderTitle = new Dictionary<string, Expression<Func<Room, object>>>();
        orderTitle.Add(nameof(Room.Room_Description),x=>x.Room_Description);
        orderTitle.Add(nameof(Room.Room_Id),x=>x.Room_Id);
        orderTitle.Add(nameof(Room.Room_Status),x=>x.Room_Status);
        orderTitle.Add(nameof(Room.Room_Price),x=>x.Room_Price);
        var orderDetails=!string.IsNullOrEmpty(orderBy)?orderBy:"Room_Id";
        var directionDefined=direction!=null?direction.ToLower():"asc";
        room=directionDefined==SortDirection.Asc.ToLower()?room.OrderBy(orderTitle[orderDetails]):room.OrderByDescending(orderTitle[orderDetails]);
        return room.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();
    }
    
    public async Task<List<Room>> GetAllRooms()
    {
        return await _context.Rooms.ToListAsync();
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
     rooms.RoomType=room.RoomType;
     rooms.CurrentOccupancy=room.CurrentOccupancy;
     rooms.Capacity=room.Capacity;
     _context.Rooms.Update(rooms);
     
     return room;
    }

    public void  DeleteRoom(Room room)
    {
        _context.Rooms.Remove(room);
       
    }
    
    public async Task<List<Room?>> GetAllRoomtoReccomend()
    {
       return await _context.Rooms.ToListAsync();
    }
}