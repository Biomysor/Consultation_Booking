using ConsultationBookingSystem.Application.Authentication.Common;
using ConsultationBookingSystem.Application.Authentication.Login;
using ConsultationBookingSystem.Application.Authentication.Register;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Domain.UserRole;
using ConsultationBookingSystem.Infrastructure.Authentication;
using ConsultationBookingSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ConsultationBookingSystem.Infrastructure.Services.Authintication;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }
    
    public async Task<AuthenticationResult> Register(RegisterRequest request)
    {
        request.Email = request.Email.Trim();

        var existingUser = await _userManager.FindByEmailAsync(request.Email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("User with specified email already exists");
        }

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FullName = request.FullName
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return new AuthenticationResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Role = string.Empty,
            Token = string.Empty
        };
    }

    public async Task<AuthenticationResult> Login(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            throw new Exception("Invalid email or password.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, request.Password);

        if (!isPasswordValid)
        {
            throw new Exception("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateJwtToken(user, roles);

        return new AuthenticationResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty,
            Token = token
        };
    }
}