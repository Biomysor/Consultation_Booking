using ConsultationBookingSystem.Application.Authentication.Commands.Register;
using ConsultationBookingSystem.Application.Authentication.Common;
using ConsultationBookingSystem.Application.Authentication.Queries;
using ConsultationBookingSystem.Contracts.Authintication;
using Mapster;

namespace ConsultationBookingSystem.Api.Common.Mapping;

public class AuthMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterRequest, RegisterCommand>();
        config.NewConfig<LoginRequest, LoginQuery>();
        config.NewConfig<AuthenticationResult, AuthenticationResponce>()
            .Map(dest => dest, src => src.UserId);
    }
}