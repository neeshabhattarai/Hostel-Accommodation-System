using Hostel_Accomodation_System.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hostel_Accomodation_System.Infastructure.Persistency;

public class HostelDb:IdentityDbContext<User>
{
    public HostelDb(DbContextOptions<HostelDb> options) : base(options)
    {
        
    }
    public DbSet<Hostel> Hostels { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Payments> Payments { get; set; }
    public DbSet<Transaction> Transactions { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }
}