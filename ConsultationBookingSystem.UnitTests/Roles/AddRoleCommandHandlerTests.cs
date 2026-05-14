using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Roles.AddRole.Command;
using ConsultationBookingSystem.Domain.UserRole;
using FluentAssertions;
using Moq;

namespace ConsultationBookingSystem.UnitTests.Roles;

public class AddRoleCommandHandlerTests
{
    private readonly Mock<IRoleIdentityService> _roleIdentityServiceMock = new();

    [Fact]
    public async Task Handle_ShouldCreateRole_WhenRoleIsValid()
    {
        var command = new AddRoleCommand(UserRole.Student);

        _roleIdentityServiceMock
            .Setup(x => x.RoleExistsAsync(command.RoleName))
            .ReturnsAsync(false);

        var handler = new AddRoleCommandHandler(_roleIdentityServiceMock.Object);

        var result = await handler.Handle(command, CancellationToken.None);

        result.Message.Should().Be("Role created successfully.");
        result.Role.Should().Be(UserRole.Student);

        _roleIdentityServiceMock.Verify(
            x => x.CreateRoleAsync(UserRole.Student),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenRoleAlreadyExists()
    {
        var command = new AddRoleCommand(UserRole.Student);

        _roleIdentityServiceMock
            .Setup(x => x.RoleExistsAsync(command.RoleName))
            .ReturnsAsync(true);

        var handler = new AddRoleCommandHandler(_roleIdentityServiceMock.Object);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Role already exists.");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenRoleIsInvalid()
    {
        var command = new AddRoleCommand("InvalidRole");

        var handler = new AddRoleCommandHandler(_roleIdentityServiceMock.Object);

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Invalid role.");
    }
}