using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Infrastructure.Identity;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.IntegrationTests;

public class StudentRepositoryTests
{
    [Fact]
    public async Task GetByEmailAsync_ShouldReturnStudent_WhenUserWithEmailExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            Email = "student@test.com",
            UserName = "student@test.com",
            FullName = "Student Test"
        };

        var student = Student.Create(
            user.Id,
            "IC-33");

        context.Users.Add(user);
        context.Students.Add(student);

        await context.SaveChangesAsync();

        var repository = new StudentRepository(context);

        var result = await repository.GetByEmailAsync("student@test.com");

        result.Should().NotBeNull();
        result!.Id.Should().Be(student.Id);
        result.UserId.Should().Be(user.Id);
        result.GroupName.Should().Be("IC-33");
        result.AbsenceCount.Should().Be(0);
        result.HasPenalty.Should().BeFalse();
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnStudent_WhenStudentExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var student = Student.Create(
            "student-user-id",
            "IC-33");

        context.Students.Add(student);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context);

        var result = await repository.GetByUserIdAsync("student-user-id");

        result.Should().NotBeNull();
        result!.Id.Should().Be(student.Id);
        result.UserId.Should().Be("student-user-id");
        result.GroupName.Should().Be("IC-33");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnStudent_WhenStudentExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var student = Student.Create(
            "student-user-id",
            "IC-33");

        context.Students.Add(student);
        await context.SaveChangesAsync();

        var repository = new StudentRepository(context);

        var result = await repository.GetByIdAsync(student.Id);

        result.Should().NotBeNull();
        result!.Id.Should().Be(student.Id);
    }
}