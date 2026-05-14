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

        var student = Student.Create(
            "student-user-id",
            "IC-33");

        context.Students.Add(student);

        var result = await unitOfWork.SaveChangesAsync();

        result.Should().BeGreaterThan(0);

        var savedStudent = await context.Students
            .FirstOrDefaultAsync(x => x.Id == student.Id);

        savedStudent.Should().NotBeNull();
        savedStudent!.UserId.Should().Be("student-user-id");
        savedStudent.GroupName.Should().Be("IC-33");
        savedStudent.AbsenceCount.Should().Be(0);
        savedStudent.HasPenalty.Should().BeFalse();
    }
}