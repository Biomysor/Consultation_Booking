using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.IntegrationTests;

public class ConsultationRepositoryTests
{
    [Fact]
    public async Task GetByLecturerIdOrderedByPriorityAsync_ShouldReturnConsultationsOrderedByPriority()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var lecturerId = Guid.NewGuid();

        var lowPriorityConsultation = new Consultation
        {
            Id = Guid.NewGuid(),
            LecturerId = lecturerId,
            StudentId = Guid.NewGuid(),
            ConsultationDate = new DateOnly(2026, 5, 15),
            DurationMinutes = 30,
            Category = ConsultationCategory.Theory,
            Status = BookingStatus.Pending,
            Priority = 70,
            CreatedAt = DateTime.UtcNow
        };

        var highPriorityConsultation = new Consultation
        {
            Id = Guid.NewGuid(),
            LecturerId = lecturerId,
            StudentId = Guid.NewGuid(),
            ConsultationDate = new DateOnly(2026, 5, 14),
            DurationMinutes = 20,
            Category = ConsultationCategory.LabPassing,
            Status = BookingStatus.Pending,
            Priority = 280,
            CreatedAt = DateTime.UtcNow
        };

        context.Consultations.AddRange(
            lowPriorityConsultation,
            highPriorityConsultation);

        await context.SaveChangesAsync();

        var repository = new ConsultationRepository(context);

        var result = await repository.GetByLecturerIdOrderedByPriorityAsync(lecturerId);

        result.Should().HaveCount(2);
        result[0].Priority.Should().Be(280);
        result[1].Priority.Should().Be(70);
    }

    [Fact]
    public async Task GetByStudentLecturerAndDateAsync_ShouldReturnCorrectConsultation()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var studentId = Guid.NewGuid();
        var lecturerId = Guid.NewGuid();
        var consultationDate = new DateOnly(2026, 5, 14);

        var consultation = new Consultation
        {
            Id = Guid.NewGuid(),
            StudentId = studentId,
            LecturerId = lecturerId,
            ConsultationDate = consultationDate,
            DurationMinutes = 30,
            Category = ConsultationCategory.LabPassing,
            Status = BookingStatus.Pending,
            Priority = 270,
            CreatedAt = DateTime.UtcNow
        };

        context.Consultations.Add(consultation);
        await context.SaveChangesAsync();

        var repository = new ConsultationRepository(context);

        var result = await repository.GetByStudentLecturerAndDateAsync(
            studentId,
            lecturerId,
            consultationDate);

        result.Should().NotBeNull();
        result!.Id.Should().Be(consultation.Id);
    }
}
