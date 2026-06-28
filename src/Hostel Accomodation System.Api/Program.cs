using Hostel_Accomodation_System.Domain.Constant;
using Hostel_Accomodation_System.Domain.Extensions;
using Hostel_Accomodation_System.Domain.Service;
using Hostel_Accomodation_System.Middleware;
using Hostel_Accomodation_System.Token;
using Hostel_Accomodation_Sytem.Application.Extensions;
using Hostel_Accomodation_Sytem.Application.Service;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Stripe;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddInfastructureService(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.Configure<SMTPUser>(builder.Configuration.GetSection("SMTP"));
builder.Services.AddHttpContextAccessor();
builder.Services.Configure<StripeKey>(builder.Configuration.GetSection("Stripe"));
builder.Services.AddScoped<StripeService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("policy",opt =>
    {
        opt.WithOrigins("http://localhost:5173").AllowAnyMethod().AllowAnyHeader().AllowCredentials();
    });
});
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme
    {
        Scheme = "Bearer",
        Type = SecuritySchemeType.Http
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new List<string>()
        }
    });
});
builder.Services.AddControllers();
builder.Services.AddAuthentication(opt =>
{
    opt.DefaultAuthenticateScheme=JwtBearerDefaults.AuthenticationScheme;
    opt.DefaultChallengeScheme=JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration.GetValue<string>("JWT:Key")))
        
    };
});
builder.Services.AddAuthorizationBuilder().AddPolicy("IsAdmin", policy => policy.RequireRole("admin"));
builder.Services.AddScoped<IGenerateToken,GenerateToken>();

builder.Services.AddSingleton<GlobalMiddlewareHanlder>();
builder.Host.UseSerilog((context, configuration) =>
{
configuration.ReadFrom.Configuration(context.Configuration);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors("policy");
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/images")),
    RequestPath = "/images",
});
app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<GlobalMiddlewareHanlder>();
app.MapControllers();

app.Run();

public partial class Program
{
    
}