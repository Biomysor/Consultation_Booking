using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Services.Booking;
using FluentAssertions;

namespace ConsultationBookingSystem.UnitTests;

public class CountPriorityServiceTests
{
    private readonly CountPriorityService _service = new();

    [Fact]
    public void CountPriority_ShouldReturnZero_WhenStudentHasPenalty()
    {
        var result = _service.CountPriority(
            ConsultationCategory.LabPassing,
            30,
            true);

        result.Should().Be(0);
    }

    [Fact]
    public void CountPriority_ShouldReturnCorrectPriority_ForLabPassing()
    {
        var result = _service.CountPriority(
            ConsultationCategory.LabPassing,
            30,
            false);

        result.Should().Be(270);
    }

    [Fact]
    public void CountPriority_ShouldReturnCorrectPriority_ForLabCodeReview()
    {
        var result = _service.CountPriority(
            ConsultationCategory.LabCodeReview,
            20,
            false);

        result.Should().Be(180);
    }

    [Fact]
    public void CountPriority_ShouldReturnCorrectPriority_ForTheory()
    {
        var result = _service.CountPriority(
            ConsultationCategory.Theory,
            15,
            false);

        result.Should().Be(85);
    }
}
