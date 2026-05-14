using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.IntegrationTests;

public class UnitOfWorkTests
{
    [Fact]
    public async Task SaveChangesAsync_ShouldSaveChangesToDatabase()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var unitOfWork = new UnitOfWork(context);

        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = "student-user-id",
            GroupName = "IC-33",
            AbsenceCount = 0,
            HasPenalty = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Students.Add(student);

        var result = await unitOfWork.SaveChangesAsync();

        result.Should().BeGreaterThan(0);

        var savedStudent = await context.Students
            .FirstOrDefaultAsync(x => x.Id == student.Id);

        savedStudent.Should().NotBeNull();
    }
}