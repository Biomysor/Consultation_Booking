using ConsultationBookingSystem.Application.Authentication.Common;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using MediatR;

namespace ConsultationBookingSystem.Application.Authentication.Queries;

public class LoginQueryHandler : IRequestHandler<LoginQuery, AuthenticationResult>
{
    private readonly IIdentityService _identityService;

    public LoginQueryHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthenticationResult> Handle(
        LoginQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.LoginAsync(
            request.Email,
            request.Password);

        return new AuthenticationResult
        (
            result.UserId,
            result.Email,
            result.Role,
            result.Token
        );
    }
}