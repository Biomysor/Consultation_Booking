using ConsultationBookingSystem.Application.Authentication.Common;
using ConsultationBookingSystem.Application.Authentication.Login;
using ConsultationBookingSystem.Application.Authentication.Register;

namespace ConsultationBookingSystem.Application.Interfaces.Authinticate;

public interface IAuthService
{
    Task<AuthenticationResult> Register(RegisterRequest request);
    Task<AuthenticationResult> Login(LoginRequest request);
}