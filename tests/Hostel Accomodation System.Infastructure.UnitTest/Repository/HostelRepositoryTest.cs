using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Hostel_Accomodation_System.Infastructure.Repository;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.UnitTest.Repository;

public class HostelRepositoryTest
{
    
    [SetUp]
    public void Setup()
    {
    }
    private HostelDb CreateHostelDb(){
        var dbContextOptions = new DbContextOptionsBuilder().UseInMemoryDatabase(databaseName:Guid.NewGuid().ToString());
 return new HostelDb(dbContextOptions.Options);
    }

    [Test]
    public async Task CreateHostel_ReturnsSuccess()
    {
            ;
        using (var context =CreateHostelDb() )
        {
            var hostelRepo = new HostelRepository(context);
            var hostel=await hostelRepo.AddHostel(new Hostel
            {
            Name = "test",
            HostelId = Guid.NewGuid().ToString(),
            Address = "test",
            PhoneNumber = "978832"
            });
           Assert.NotNull(hostel);
           Assert.AreEqual(context.Hostels.Count(),1);
        }
    }
    [Test]
    public async Task GetHostelById_ReturnsHostel()
    {
            using var context = CreateHostelDb();
                var hostelRepo = new HostelRepository(context);
              await  context.Hostels.AddAsync(new Hostel
                {
                    Name = "test",
                    HostelId = "3333",
                    Address = "test",
                    PhoneNumber = "978832"
                });
               await context.SaveChangesAsync();
               Assert.True(context.Hostels.Count()>=1);
                var hostel = await hostelRepo.GetHostelById("3333");
                Assert.NotNull(hostel);
                Assert.AreEqual("test", hostel.Name);
        
    }
    [Test]
    public async Task GetHostelById_ReturnsNull()
    {
        using (var context = CreateHostelDb())
        {
            var hostelRepo = new HostelRepository(context);
            var hostel = await hostelRepo.GetHostelById("3333");
            Assert.Null(hostel);
        }
    }
    [Test]
    public async Task DeleteHostel_ReturnHostelDelete()
    {

       using var context = CreateHostelDb();
        
            var hostelRepo = new HostelRepository(context);
            await  context.Hostels.AddAsync(new Hostel
            {
                Name = "test",
                HostelId = "3333",
                Address = "test",
                PhoneNumber = "978832"
            });
            await context.SaveChangesAsync();
            Assert.True(context.Hostels.Count()>=1);
            var hostel = await hostelRepo.GetHostelById("3333");
           await hostelRepo.DeleteHostel(hostel);
           Assert.AreEqual(context.Hostels.Count(),0);
        
    }
    [Test]
    public async Task DeleteHostel_ReturnsNullException()
    {
        using (var context = CreateHostelDb())
        {
            var hostelRepo = new HostelRepository(context);
            var hostel = await hostelRepo.GetHostelById("3333");
            Assert.Null(hostel);
            var result=Assert.ThrowsAsync<ArgumentNullException>(async ()=>await hostelRepo.DeleteHostel(hostel));
            Assert.That(result,Is.TypeOf<ArgumentNullException>());
        }
    }

}