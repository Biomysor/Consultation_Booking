using ConsultationBookingSystem.Infrastructure.Identity;
using ConsultationBookingSystem.Infrastructure.Services.Authintication;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace ConsultationBookingSystem.UnitTests.User;

public class UserLookupServiceTests
{
    private static Mock<UserManager<ApplicationUser>> CreateUserManagerMock()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();

        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!,
            null!);
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnUserLookupResult_WhenUserExists()
    {
        var userManagerMock = CreateUserManagerMock();

        var user = new ApplicationUser
        {
            Id = "user-id",
            Email = "student@test.com",
            UserName = "student@test.com",
            FullName = "Student Test"
        };

        userManagerMock
            .Setup(x => x.FindByEmailAsync("student@test.com"))
            .ReturnsAsync(user);

        var service = new UserLookupService(userManagerMock.Object);

        var result = await service.GetByEmailAsync("student@test.com");

        result.Should().NotBeNull();
        result!.UserId.Should().Be("user-id");
        result.Email.Should().Be("student@test.com");
        result.FullName.Should().Be("Student Test");
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var userManagerMock = CreateUserManagerMock();

        userManagerMock
            .Setup(x => x.FindByEmailAsync("missing@test.com"))
            .ReturnsAsync((ApplicationUser?)null);

        var service = new UserLookupService(userManagerMock.Object);

        var result = await service.GetByEmailAsync("missing@test.com");

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnUserLookupResult_WhenUserExists()
    {
        var userManagerMock = CreateUserManagerMock();

        var user = new ApplicationUser
        {
            Id = "user-id",
            Email = "lecturer@test.com",
            UserName = "lecturer@test.com",
            FullName = "Lecturer Test"
        };

        userManagerMock
            .Setup(x => x.FindByIdAsync("user-id"))
            .ReturnsAsync(user);

        var service = new UserLookupService(userManagerMock.Object);

        var result = await service.GetByUserIdAsync("user-id");

        result.Should().NotBeNull();
        result!.UserId.Should().Be("user-id");
        result.Email.Should().Be("lecturer@test.com");
        result.FullName.Should().Be("Lecturer Test");
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        var userManagerMock = CreateUserManagerMock();

        userManagerMock
            .Setup(x => x.FindByIdAsync("missing-id"))
            .ReturnsAsync((ApplicationUser?)null);

        var service = new UserLookupService(userManagerMock.Object);

        var result = await service.GetByUserIdAsync("missing-id");

        result.Should().BeNull();
    }
}