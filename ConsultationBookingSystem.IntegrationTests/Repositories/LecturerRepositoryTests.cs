using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Infrastructure.Identity;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.IntegrationTests;

public class LecturerRepositoryTests
{
    [Fact]
    public async Task GetByEmailAsync_ShouldReturnLecturer_WhenUserWithEmailExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var user = new ApplicationUser
        {
            Id = Guid.NewGuid().ToString(),
            Email = "lecturer@test.com",
            UserName = "lecturer@test.com",
            FullName = "Lecturer Test"
        };

        var lecturer = Lecturer.Create(
            user.Id,
            "Computer Science");

        context.Users.Add(user);
        context.Lecturers.Add(lecturer);

        await context.SaveChangesAsync();

        var repository = new LecturerRepository(context);

        var result = await repository.GetByEmailAsync("lecturer@test.com");

        result.Should().NotBeNull();
        result!.Id.Should().Be(lecturer.Id);
        result.UserId.Should().Be(user.Id);
        result.Department.Should().Be("Computer Science");
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnLecturer_WhenLecturerExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var lecturer = Lecturer.Create(
            "lecturer-user-id",
            "Computer Science");

        context.Lecturers.Add(lecturer);
        await context.SaveChangesAsync();

        var repository = new LecturerRepository(context);

        var result = await repository.GetByUserIdAsync("lecturer-user-id");

        result.Should().NotBeNull();
        result!.Id.Should().Be(lecturer.Id);
        result.UserId.Should().Be("lecturer-user-id");
        result.Department.Should().Be("Computer Science");
    }
}