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

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            Department = "Computer Science",
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.Lecturers.Add(lecturer);

        await context.SaveChangesAsync();

        var repository = new LecturerRepository(context);

        var result = await repository.GetByEmailAsync("lecturer@test.com");

        result.Should().NotBeNull();
        result!.Id.Should().Be(lecturer.Id);
        result.UserId.Should().Be(user.Id);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnLecturer_WhenLecturerExists()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = "lecturer-user-id",
            Department = "Computer Science",
            CreatedAt = DateTime.UtcNow
        };

        context.Lecturers.Add(lecturer);
        await context.SaveChangesAsync();

        var repository = new LecturerRepository(context);

        var result = await repository.GetByUserIdAsync("lecturer-user-id");

        result.Should().NotBeNull();
        result!.Id.Should().Be(lecturer.Id);
    }
}