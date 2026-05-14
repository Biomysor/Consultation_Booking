using ConsultationBookingSystem.Application.Authentication.User;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ConsultationBookingSystem.Infrastructure.Services.Authintication;

public class UserLookupService : IUserLookupService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserLookupService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<UserLookupResult?> GetByEmailAsync(string email)
    {
        var user = await _userManager.FindByEmailAsync(email);

        if (user is null)
        {
            return null;
        }

        return new UserLookupResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName
        };
    }

    public async Task<UserLookupResult?> GetByUserIdAsync(string userId)
    {    
        var user = await _userManager.FindByIdAsync(userId);

        if (user is null)
        {
            return null;
        }

        return new UserLookupResult
        {
            UserId = user.Id,
            Email = user.Email ?? string.Empty,
            FullName = user.FullName
        };
    }
}