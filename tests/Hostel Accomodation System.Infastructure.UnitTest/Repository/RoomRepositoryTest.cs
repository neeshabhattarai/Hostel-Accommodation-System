using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Hostel_Accomodation_System.Infastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.UnitTest.Repository;
[TestFixture]
public class RoomRepositoryTest
{
    private HostelDb GetHostelDb()
    {
        var dbcontext=new DbContextOptionsBuilder<HostelDb>().
            UseInMemoryDatabase(databaseName:Guid.NewGuid().ToString()).Options;
        return new HostelDb(dbcontext);
    }

    [Test]
    public async Task GetAllRooms_ShouldReturnAllRooms()
    {
       using var context = GetHostelDb();
       context.Hostels.Add(new Hostel
       {
           HostelId = "2222",
           Name = "Hostel",
           Address = "Hostel",
           PhoneNumber = "Hostel",
       });
       var roomRepository = new RoomRepository(context);

       var room=await roomRepository.AddRoom(new Room()
       {
           HostelId = "2222",
           Room_Id = 222,
           Room_Description = "Room Description",
           Room_Price = 2000,
           Room_Image = "t"
       });
       Assert.NotNull(room);
    }

    [Test]
    public async Task GetRoomById_ShouldReturnRoom()
    {
        using var context = GetHostelDb();
        var roomRepository = new RoomRepository(context);
       await context.Hostels.AddAsync(new Hostel
        {
            HostelId = "2222",
            Name = "Hostel",
            Address = "Hostel",
            PhoneNumber = "Hostel"
        });
       await roomRepository.AddRoom(new Room
        {
            HostelId = "2222",
            Room_Id = 222,
            Room_Description = "Room Description",
            Room_Price = 2000,
            Room_Image = "t",
            Room_Status = Status.Full
        });
        Assert.True(context.Rooms.Count()==1);
        var room = await roomRepository.GetRoomById(222);
        Assert.NotNull(room);
        Assert.AreEqual(room.Room_Description,"Room Description");
        
    }
    [Test]
    public async Task GetRoomById_ShouldReturnNull()
    {
        using var context = GetHostelDb();
        var roomRepository = new RoomRepository(context);
        var room = await roomRepository.GetRoomById(222);
        Assert.Null(room);
    }
    
    [Test]
    public async Task UpdateRoom_ShouldReturnRoom()
    {
        using var context = GetHostelDb();
        var roomRepository = new RoomRepository(context);
        await context.Hostels.AddAsync(new Hostel
        {
            HostelId = "2222",
            Name = "Hostel",
            Address = "Hostel",
            PhoneNumber = "Hostel"
        });
        var roomAdd = new Room
        {
            HostelId = "2222",
            Room_Id = 222,
            Room_Description = "Room Description",
            Room_Price = 2000,
            Room_Image = "t",
            Room_Status = Status.Full
        };
        await roomRepository.AddRoom(roomAdd);
        Assert.True(context.Rooms.Count() == 1);
        var room = await roomRepository.GetRoomById(222);
        Assert.NotNull(room);
        Assert.AreEqual(room.Room_Description,"Room Description");
        var roomUpdate = await roomRepository.UpdateRoom(new Room
        {
            HostelId = roomAdd.HostelId,
            Room_Id = roomAdd.Room_Id,
            Room_Description = "Clean Room",
            Room_Price = 5000,
            Room_Image = "t",
        });
        Assert.NotNull(roomUpdate);
        Assert.True(roomUpdate.Room_Image == "t");
        Assert.True(roomUpdate.Room_Price == 5000);

    }
    [Test]
    public async Task UpdateRoom_ShouldReturnNull()
    {
        using var context = GetHostelDb();
        var roomRepository = new RoomRepository(context);
        var roomUpdate = await roomRepository.UpdateRoom(new Room
        {
            HostelId = "222",
            Room_Id = 222,
            Room_Description = "Clean Room",
            Room_Price = 5000,
            Room_Image = "t",
        });
        Assert.Null(roomUpdate);
    }
    [Test]
    public async Task DeleteRoom_ShouldReturnRoom()
    {
        using var context = GetHostelDb();
        var roomRepository = new RoomRepository(context);
        await context.Hostels.AddAsync(new Hostel
        {
            HostelId = "2222",
            Name = "Hostel",
            Address = "Hostel",
            PhoneNumber = "Hostel"
        });
        await roomRepository.AddRoom(new Room
        {
            HostelId = "2222",
            Room_Id = 222,
            Room_Description = "Room Description",
            Room_Price = 2000,
            Room_Image = "t",
            Room_Status = Status.Full
        });
        Assert.True(context.Rooms.Count()==1);
        var room = await roomRepository.GetRoomById(222);
        Assert.NotNull(room);
        Assert.AreEqual(room.Room_Description,"Room Description"); 
        await roomRepository.DeleteRoom(room);
        Assert.True(context.Rooms.Count()==0);
    }
}