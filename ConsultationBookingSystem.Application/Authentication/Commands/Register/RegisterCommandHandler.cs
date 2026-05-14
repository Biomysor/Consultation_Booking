using ConsultationBookingSystem.Application.Authentication.Common;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ConsultationBookingSystem.Application.Authentication.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResult>
{
    private readonly IIdentityService _identityService;

    public RegisterCommandHandler(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    public async Task<AuthenticationResult> Handle(
        RegisterCommand request,
        CancellationToken cancellationToken)
    {
        var result = await _identityService.RegisterAsync(
            request.Email,
            request.Password,
            request.FullName);

        return new AuthenticationResult(
            result.UserId,
            result.Email,
            string.Empty,
            string.Empty);
    }
}