using ConsultationBookingSystem.Application.Authentication.Roles;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Domain.UserRole;
using ConsultationBookingSystem.Infrastructure.Identity;
using ConsultationBookingSystem.Infrastructure.Services.Authintication;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;

namespace ConsultationBookingSystem.UnitTests.Roles;

public class RoleServiceTests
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

    private static Mock<RoleManager<IdentityRole>> CreateRoleManagerMock()
    {
        var store = new Mock<IRoleStore<IdentityRole>>();

        return new Mock<RoleManager<IdentityRole>>(
            store.Object,
            null!,
            null!,
            null!,
            null!);
    }

    [Fact]
    public async Task AddRoleAsync_ShouldCreateRole_WhenRoleIsValid()
    {
        var roleManagerMock = CreateRoleManagerMock();
        var userManagerMock = CreateUserManagerMock();

        var studentRepositoryMock = new Mock<IStudentRepository>();
        var lecturerRepositoryMock = new Mock<ILecturerRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        var request = new AddRoleRequest
        {
            RoleName = UserRole.Student
        };

        roleManagerMock
            .Setup(x => x.RoleExistsAsync(request.RoleName))
            .ReturnsAsync(false);

        roleManagerMock
            .Setup(x => x.CreateAsync(It.IsAny<IdentityRole>()))
            .ReturnsAsync(IdentityResult.Success);

        var service = new RoleService(
            roleManagerMock.Object,
            userManagerMock.Object,
            lecturerRepositoryMock.Object,
            studentRepositoryMock.Object,
            unitOfWorkMock.Object);

        var result = await service.AddRoleAsync(request);

        result.Message.Should().Be("Role created successfully.");
        result.Role.Should().Be(UserRole.Student);

        roleManagerMock.Verify(x => x.CreateAsync(It.IsAny<IdentityRole>()), Times.Once);
    }

    [Fact]
    public async Task AddRoleAsync_ShouldThrow_WhenRoleAlreadyExists()
    {
        var roleManagerMock = CreateRoleManagerMock();
        var userManagerMock = CreateUserManagerMock();

        var studentRepositoryMock = new Mock<IStudentRepository>();
        var lecturerRepositoryMock = new Mock<ILecturerRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        var request = new AddRoleRequest
        {
            RoleName = UserRole.Student
        };

        roleManagerMock
            .Setup(x => x.RoleExistsAsync(request.RoleName))
            .ReturnsAsync(true);

        var service = new RoleService(
            roleManagerMock.Object,
            userManagerMock.Object,
            lecturerRepositoryMock.Object,
            studentRepositoryMock.Object,
            unitOfWorkMock.Object);

        var act = async () => await service.AddRoleAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Role already exists.");
    }

    [Fact]
    public async Task AssignRoleAsync_ShouldAssignStudentRoleAndCreateStudentProfile()
    {
        var roleManagerMock = CreateRoleManagerMock();
        var userManagerMock = CreateUserManagerMock();

        var studentRepositoryMock = new Mock<IStudentRepository>();
        var lecturerRepositoryMock = new Mock<ILecturerRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        var user = new ApplicationUser
        {
            Id = "student-user-id",
            Email = "student@test.com",
            UserName = "student@test.com",
            FullName = "Student Test"
        };

        var request = new AssignRoleRequest
        {
            Email = "student@test.com",
            RoleName = UserRole.Student,
            GroupName = "IC-33"
        };

        userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        roleManagerMock
            .Setup(x => x.RoleExistsAsync(request.RoleName))
            .ReturnsAsync(true);

        userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string>());

        userManagerMock
            .Setup(x => x.AddToRoleAsync(user, request.RoleName))
            .ReturnsAsync(IdentityResult.Success);

        unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var service = new RoleService(
            roleManagerMock.Object,
            userManagerMock.Object,
            lecturerRepositoryMock.Object,
            studentRepositoryMock.Object,
            unitOfWorkMock.Object);

        var result = await service.AssignRoleAsync(request);

        result.Message.Should().Be("Role assigned successfully.");
        result.Email.Should().Be(user.Email);
        result.Role.Should().Be(UserRole.Student);

        studentRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Student>(s =>
                s.UserId == user.Id &&
                s.GroupName == request.GroupName &&
                s.HasPenalty == false &&
                s.AbsenceCount == 0)),
            Times.Once);

        unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AssignRoleAsync_ShouldAssignLecturerRoleAndCreateLecturerProfile()
    {
        var roleManagerMock = CreateRoleManagerMock();
        var userManagerMock = CreateUserManagerMock();

        var studentRepositoryMock = new Mock<IStudentRepository>();
        var lecturerRepositoryMock = new Mock<ILecturerRepository>();
        var unitOfWorkMock = new Mock<IUnitOfWork>();

        var user = new ApplicationUser
        {
            Id = "lecturer-user-id",
            Email = "lecturer@test.com",
            UserName = "lecturer@test.com",
            FullName = "Lecturer Test"
        };

        var request = new AssignRoleRequest
        {
            Email = "lecturer@test.com",
            RoleName = UserRole.Lecturer,
            Department = "Computer Science"
        };

        userManagerMock
            .Setup(x => x.FindByEmailAsync(request.Email))
            .ReturnsAsync(user);

        roleManagerMock
            .Setup(x => x.RoleExistsAsync(request.RoleName))
            .ReturnsAsync(true);

        userManagerMock
            .Setup(x => x.GetRolesAsync(user))
            .ReturnsAsync(new List<string>());

        userManagerMock
            .Setup(x => x.AddToRoleAsync(user, request.RoleName))
            .ReturnsAsync(IdentityResult.Success);

        unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var service = new RoleService(
            roleManagerMock.Object,
            userManagerMock.Object,
            lecturerRepositoryMock.Object,
            studentRepositoryMock.Object,
            unitOfWorkMock.Object);

        var result = await service.AssignRoleAsync(request);

        result.Message.Should().Be("Role assigned successfully.");
        result.Email.Should().Be(user.Email);
        result.Role.Should().Be(UserRole.Lecturer);

        lecturerRepositoryMock.Verify(
            x => x.AddAsync(It.Is<Lecturer>(l =>
                l.UserId == user.Id &&
                l.Department == request.Department)),
            Times.Once);

        unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }
}