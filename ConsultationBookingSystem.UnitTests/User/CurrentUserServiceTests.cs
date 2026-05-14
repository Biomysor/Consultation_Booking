using System.Security.Claims;
using ConsultationBookingSystem.Infrastructure.Services.User;
using FluentAssertions;
using Microsoft.AspNetCore.Http;

namespace ConsultationBookingSystem.UnitTests.User;

public class CurrentUserServiceTests
{
    [Fact]
    public void GetUserId_ShouldReturnUserId_WhenClaimExists()
    {
        var userId = "test-user-id";

        var httpContext = new DefaultHttpContext
        {
            User = new ClaimsPrincipal(new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId)
            }))
        };

        var accessor = new HttpContextAccessor
        {
            HttpContext = httpContext
        };

        var service = new CurrentUserService(accessor);

        var result = service.GetUserId();

        result.Should().Be(userId);
    }

    [Fact]
    public void GetUserId_ShouldReturnNull_WhenHttpContextIsNull()
    {
        var accessor = new HttpContextAccessor
        {
            HttpContext = null
        };

        var service = new CurrentUserService(accessor);

        var result = service.GetUserId();

        result.Should().BeNull();
    }
}