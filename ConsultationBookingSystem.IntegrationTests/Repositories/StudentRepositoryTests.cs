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

        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            GroupName = "IC-33",
            AbsenceCount = 0,
            HasPenalty = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.Add(user);
        context.Students.Add(student);

        await context.SaveChangesAsync();

        var repository = new StudentRepository(context);

        var result = await repository.GetByEmailAsync("student@test.com");

        result.Should().NotBeNull();
        result!.Id.Should().Be(student.Id);
        result.UserId.Should().Be(user.Id);
    }
}