using System.Security.Claims;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using Microsoft.AspNetCore.Http;

namespace ConsultationBookingSystem.Infrastructure.Services.User;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? GetUserId()
    {
        return _httpContextAccessor
            .HttpContext?
            .User
            .FindFirst(ClaimTypes.NameIdentifier)?
            .Value;
    }
}