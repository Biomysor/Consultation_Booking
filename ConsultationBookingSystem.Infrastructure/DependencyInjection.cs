using System.Text;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Infrastructure.Authentication;
using ConsultationBookingSystem.Infrastructure.Identity;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using ConsultationBookingSystem.Infrastructure.Services.Authintication;
using ConsultationBookingSystem.Infrastructure.Services.Booking;
using ConsultationBookingSystem.Infrastructure.Services.User;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace ConsultationBookingSystem.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
        });

        services
            .AddIdentity<ApplicationUser, IdentityRole>()
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

        services.Configure<JwtSettings>(
            configuration.GetSection("JwtSettings"));

        services.AddHttpContextAccessor();
        services.AddScoped<JwtTokenGenerator>();
        services.AddScoped<IStudentRepository, StudentRepository>();
        services.AddScoped<ILecturerRepository, LecturerRepository>();
        services.AddScoped<IConsultationRepository, ConsultationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICurrentUserService, CurrentUserService>();
        services.AddScoped<IUserLookupService, UserLookupService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ICountPriorityService, CountPriorityService>();
        
        var jwtSettings = configuration
            .GetSection("JwtSettings")
            .Get<JwtSettings>();

        services
            .AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,

                    ValidIssuer = jwtSettings!.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Secret))
                };
            });

        services.AddAuthorization();

        return services;
    }
}