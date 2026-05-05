using FluentValidation;
using FluentValidation.AspNetCore;
using Hostel_Accomodation_Sytem.Application.Hostel.Command.CreateHostel;
using Microsoft.Extensions.DependencyInjection;

namespace Hostel_Accomodation_Sytem.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static void AddApplicationServices(this IServiceCollection services)
    {
        services.AddMediatR(opt =>
        {
            opt.RegisterServicesFromAssembly(typeof(ServiceCollectionExtensions).Assembly);
        });
        services.AddFluentValidation(x => x.RegisterValidatorsFromAssemblyContaining<CreateHostelHandler>());
        services.AddAutoMapper(typeof(ServiceCollectionExtensions).Assembly);
    }
}