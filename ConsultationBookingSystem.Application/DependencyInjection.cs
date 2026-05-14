using ConsultationBookingSystem.Application.Authentication.Commands.Register;
using ConsultationBookingSystem.Application.Authentication.Queries;
using MediatR;
using Microsoft.Extensions.DependencyInjection;

namespace ConsultationBookingSystem.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
        
        return services;
    }
}