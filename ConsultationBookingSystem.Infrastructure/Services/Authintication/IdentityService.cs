using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Infrastructure.Authentication;
using ConsultationBookingSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ConsultationBookingSystem.Infrastructure.Services.Authintication;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<bool> UserExistsByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());

        return user is not null;
    }

    public async Task<IdentityRegisterResult> RegisterAsync(
        string email,
        string password,
        string fullName)
    {
        email = email.Trim();

        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException("User with specified email already exists");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = fullName
        };

        var result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(e => e.Description));
            throw new InvalidOperationException(errors);
        }

        return new IdentityRegisterResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty
        };
    }

    public async Task<IdentityLoginResult> LoginAsync(
        string email,
        string password)
    {
        var user = await _userManager.FindByEmailAsync(email.Trim());

        if (user is null)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
        {
            throw new InvalidOperationException("Invalid email or password.");
        }

        var roles = await _userManager.GetRolesAsync(user);

        var token = _jwtTokenGenerator.GenerateJwtToken(user, roles);

        return new IdentityLoginResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            Role = roles.FirstOrDefault() ?? string.Empty,
            Token = token
        };
    }
}