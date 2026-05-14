using ConsultationBookingSystem.Application.Specifications.Consultations;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Persistence;
using ConsultationBookingSystem.Infrastructure.Repositories;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.IntegrationTests;

public class ConsultationRepositoryTests
{
    [Fact]
    public async Task ListAsync_ShouldReturnConsultationsOrderedByPriority_WhenUsingLecturerBookingsSpecification()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var lecturerId = Guid.NewGuid();
        var studentId = Guid.NewGuid();

        var lowPriorityConsultation = Consultation.Create(
            studentId,
            lecturerId,
            new DateOnly(2026, 5, 15),
            30,
            ConsultationCategory.Theory,
            70);

        var highPriorityConsultation = Consultation.Create(
            studentId,
            lecturerId,
            new DateOnly(2026, 5, 14),
            20,
            ConsultationCategory.LabPassing,
            280);

        context.Consultations.AddRange(
            lowPriorityConsultation,
            highPriorityConsultation);

        await context.SaveChangesAsync();

        var repository = new ConsultationRepository(context);

        var specification = new LecturerBookingsByPrioritySpecification(lecturerId);

        var result = await repository.ListAsync(specification);

        result.Should().HaveCount(2);
        result[0].Priority.Should().Be(280);
        result[1].Priority.Should().Be(70);
    }

    [Fact]
    public async Task ListAsync_ShouldOrderByConsultationDate_WhenPriorityIsEqual()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new AppDbContext(options);

        var lecturerId = Guid.NewGuid();
        var studentId = Guid.NewGuid();

        var laterConsultation = Consultation.Create(
            studentId,
            lecturerId,
            new DateOnly(2026, 5, 20),
            30,
            ConsultationCategory.LabPassing,
            270);

        var earlierConsultation = Consultation.Create(
            studentId,
            lecturerId,
            new DateOnly(2026, 5, 14),
            30,
            ConsultationCategory.LabPassing,
            270);

        context.Consultations.AddRange(
            laterConsultation,
            earlierConsultation);

        await context.SaveChangesAsync();

        var repository = new ConsultationRepository(context);

        var specification = new LecturerBookingsByPrioritySpecification(lecturerId);

        var result = await repository.ListAsync(specification);

        result.Should().HaveCount(2);
        result[0].Id.Should().Be(earlierConsultation.Id);
        result[1].Id.Should().Be(laterConsultation.Id);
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

        var consultation = Consultation.Create(
            studentId,
            lecturerId,
            consultationDate,
            30,
            ConsultationCategory.LabPassing,
            270);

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