using Hostel_Accomodation_System.Domain.Entities;
using Hostel_Accomodation_System.Domain.Repository;
using Hostel_Accomodation_System.Infastructure;
using Hostel_Accomodation_System.Infastructure.Persistency;
using Hostel_Accomodation_System.Infastructure.Repository;
using Hostel_Accomodation_Sytem.Application.Service;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hostel_Accomodation_System.Domain.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddInfastructureService(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddDbContext<HostelDb>(opt =>
        {
            opt.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        });
        services.AddIdentity<User,IdentityRole>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<HostelDb>()
            .AddDefaultTokenProviders();
        services.AddScoped<IEmail, EmailService>();
        services.AddScoped<IHostel, HostelRepository>();
        services.AddScoped<IRoom, RoomRepository>();
        services.AddScoped<IToken,TokenRepository>();
        services.AddScoped<IEmployee, EmployeeRepository>();
        services.AddScoped<IBooking,BookingRepository>();
        services.AddScoped<IPayment, PaymentRepository>();
        services.AddScoped<ITransaction, TransactionRepository>();
        services.AddScoped<ICustomer,CustomerRepository>();
        services.AddScoped<IUnitofWork, UnitOfWork>();
        services.AddScoped<IStripePayment, StripePaymentService>();
        services.AddScoped<IImageService, ImageService>();
    }
}