using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Roles.AssignRole.Command;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Domain.UserRole;
using FluentAssertions;
using Moq;

namespace ConsultationBookingSystem.UnitTests.Roles;

public class AssignRoleCommandHandlerTests
{
    private readonly Mock<IRoleIdentityService> _roleIdentityServiceMock = new();
    private readonly Mock<IStudentRepository> _studentRepositoryMock = new();
    private readonly Mock<ILecturerRepository> _lecturerRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();

    private AssignRoleCommandHandler CreateHandler()
    {
        return new AssignRoleCommandHandler(
            _roleIdentityServiceMock.Object,
            _studentRepositoryMock.Object,
            _lecturerRepositoryMock.Object,
            _unitOfWorkMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldAssignStudentRoleAndCreateStudentProfile()
    {
        var command = new AssignRoleCommand(
            "student@test.com",
            UserRole.Student,
            "IC-33",
            null);

        var user = new IdentityUserResult
        {
            UserId = "student-user-id",
            Email = "student@test.com"
        };

        _roleIdentityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync(user);

        _roleIdentityServiceMock
            .Setup(x => x.RoleExistsAsync(command.RoleName))
            .ReturnsAsync(true);

        _roleIdentityServiceMock
            .Setup(x => x.GetUserRolesAsync(user.UserId))
            .ReturnsAsync(new List<string>());

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var handler = CreateHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.Message.Should().Be("Role assigned successfully.");
        result.Email.Should().Be(user.Email);
        result.Role.Should().Be(UserRole.Student);

        _roleIdentityServiceMock.Verify(
            x => x.AddUserToRoleAsync(user.UserId, UserRole.Student),
            Times.Once);

        _studentRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Student>(s =>
                s.UserId == user.UserId &&
                s.GroupName == "IC-33" &&
                s.HasPenalty == false &&
                s.AbsenceCount == 0)),
            Times.Once);

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldAssignLecturerRoleAndCreateLecturerProfile()
    {
        var command = new AssignRoleCommand(
            "lecturer@test.com",
            UserRole.Lecturer,
            null,
            "Computer Science");

        var user = new IdentityUserResult
        {
            UserId = "lecturer-user-id",
            Email = "lecturer@test.com"
        };

        _roleIdentityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync(user);

        _roleIdentityServiceMock
            .Setup(x => x.RoleExistsAsync(command.RoleName))
            .ReturnsAsync(true);

        _roleIdentityServiceMock
            .Setup(x => x.GetUserRolesAsync(user.UserId))
            .ReturnsAsync(new List<string>());

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var handler = CreateHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.Message.Should().Be("Role assigned successfully.");
        result.Email.Should().Be(user.Email);
        result.Role.Should().Be(UserRole.Lecturer);

        _roleIdentityServiceMock.Verify(
            x => x.AddUserToRoleAsync(user.UserId, UserRole.Lecturer),
            Times.Once);

        _lecturerRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Lecturer>(l =>
                l.UserId == user.UserId &&
                l.Department == "Computer Science")),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserNotFound()
    {
        var command = new AssignRoleCommand(
            "missing@test.com",
            UserRole.Student,
            "IC-33",
            null);

        _roleIdentityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync((IdentityUserResult?)null);

        var handler = CreateHandler();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User not found.");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserAlreadyHasRole()
    {
        var command = new AssignRoleCommand(
            "student@test.com",
            UserRole.Student,
            "IC-33",
            null);

        var user = new IdentityUserResult
        {
            UserId = "student-user-id",
            Email = "student@test.com"
        };

        _roleIdentityServiceMock
            .Setup(x => x.GetUserByEmailAsync(command.Email))
            .ReturnsAsync(user);

        _roleIdentityServiceMock
            .Setup(x => x.RoleExistsAsync(command.RoleName))
            .ReturnsAsync(true);

        _roleIdentityServiceMock
            .Setup(x => x.GetUserRolesAsync(user.UserId))
            .ReturnsAsync(new List<string> { UserRole.Student });

        var handler = CreateHandler();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User already has this role.");
    }
}