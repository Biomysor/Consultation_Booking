using ConsultationBookingSystem.Api.Controllers;
using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ConsultationBookingSystem.UnitTests;

public class BookingControllerTests
{
    private readonly Mock<IBookingService> _bookingServiceMock = new();

    private BookingController CreateController()
    {
        return new BookingController(_bookingServiceMock.Object);
    }

    [Fact]
    public async Task MakeBooking_ShouldReturnOk_WhenBookingIsCreated()
    {
        var request = new BookingRequest
        {
            LecturerEmail = "lecturer@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14),
            DurationMinutes = 30,
            Category = ConsultationCategory.LabPassing
        };

        var resultFromService = new BookingResult
        {
            Id = Guid.NewGuid(),
            StudentId = Guid.NewGuid(),
            LecturertId = Guid.NewGuid(),
            ConsultationDate = request.ConsultationDate,
            DurationMinutes = request.DurationMinutes,
            Category = request.Category,
            Status = BookingStatus.Pending,
            Priority = 270
        };

        _bookingServiceMock
            .Setup(x => x.MakeBookingAsync(request))
            .ReturnsAsync(resultFromService);

        var controller = CreateController();

        var actionResult = await controller.Booking(request);

        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(resultFromService);
    }

    [Fact]
    public async Task MakeBooking_ShouldReturnBadRequest_WhenServiceThrowsInvalidOperationException()
    {
        var request = new BookingRequest
        {
            LecturerEmail = "missing@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14),
            DurationMinutes = 30,
            Category = ConsultationCategory.Theory
        };

        _bookingServiceMock
            .Setup(x => x.MakeBookingAsync(request))
            .ThrowsAsync(new InvalidOperationException("Lecturer profile not found."));

        var controller = CreateController();

        var actionResult = await controller.Booking(request);

        var badRequest = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task MarkAbsent_ShouldReturnOk_WhenStudentMarkedAbsent()
    {
        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        var resultFromService = new MarkAbsentResult
        {
            Email = "student@test.com",
            FullName = "Student Test",
            Priority = 0,
            HasPenalty = true
        };

        _bookingServiceMock
            .Setup(x => x.MarkAbsentAsync(request))
            .ReturnsAsync(resultFromService);

        var controller = CreateController();

        var actionResult = await controller.MarkAbsent(request);

        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(resultFromService);
    }

    [Fact]
    public async Task MarkAbsent_ShouldReturnBadRequest_WhenServiceThrowsInvalidOperationException()
    {
        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        _bookingServiceMock
            .Setup(x => x.MarkAbsentAsync(request))
            .ThrowsAsync(new InvalidOperationException("Consultation not found."));

        var controller = CreateController();

        var actionResult = await controller.MarkAbsent(request);

        var badRequest = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().NotBeNull();
    }

    [Fact]
    public async Task GetAllLecturers_ShouldReturnOk_WithLecturerBookings()
    {
        var bookings = new List<LecturerBookingResponse>
        {
            new()
            {
                ConsultationId = Guid.NewGuid(),
                StudentEmail = "student@test.com",
                StudentFullName = "Student Test",
                ConsultationDate = new DateOnly(2026, 5, 14),
                DurationMinutes = 30,
                Category = ConsultationCategory.LabPassing,
                Status = BookingStatus.Pending,
                Priority = 270
            }
        };

        _bookingServiceMock
            .Setup(x => x.GetAllLecturersAsync())
            .ReturnsAsync(bookings);

        var controller = CreateController();

        var actionResult = await controller.GetBookings();

        var okResult = actionResult.Should().BeOfType<OkObjectResult>().Subject;
        okResult.Value.Should().Be(bookings);
    }

    [Fact]
    public async Task GetAllLecturers_ShouldReturnBadRequest_WhenServiceThrowsInvalidOperationException()
    {
        _bookingServiceMock
            .Setup(x => x.GetAllLecturersAsync())
            .ThrowsAsync(new InvalidOperationException("Lecturer profile not found."));

        var controller = CreateController();

        var actionResult = await controller.GetBookings();

        var badRequest = actionResult.Should().BeOfType<BadRequestObjectResult>().Subject;
        badRequest.Value.Should().NotBeNull();
    }
}