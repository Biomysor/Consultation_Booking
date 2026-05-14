using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Infrastructure.Services.Booking;
using FluentAssertions;
using Moq;

namespace ConsultationBookingSystem.UnitTests;

public class BookingServiceTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock = new();
    private readonly Mock<ILecturerRepository> _lecturerRepositoryMock = new();
    private readonly Mock<IConsultationRepository> _consultationRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ICountPriorityService> _countPriorityServiceMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<IUserLookupService> _userLookupServiceMock = new();

    private BookingService CreateService()
    {
        return new BookingService(
            _countPriorityServiceMock.Object,
            _studentRepositoryMock.Object,
            _lecturerRepositoryMock.Object,
            _consultationRepositoryMock.Object,
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _userLookupServiceMock.Object);
    }

    [Fact]
    public async Task MakeBookingAsync_ShouldCreateConsultation_WhenDataIsValid()
    {
        var studentUserId = "student-user-id";
        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = studentUserId,
            GroupName = "IC-33",
            HasPenalty = false
        };

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = "lecturer-user-id",
            Department = "Computer Science"
        };

        var request = new BookingRequest
        {
            LecturerEmail = "lecturer@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14),
            DurationMinutes = 30,
            Category = ConsultationCategory.LabPassing
        };

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(studentUserId);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(studentUserId))
            .ReturnsAsync(student);

        _lecturerRepositoryMock
            .Setup(x => x.GetByEmailAsync(request.LecturerEmail))
            .ReturnsAsync(lecturer);

        _countPriorityServiceMock
            .Setup(x => x.CountPriority(request.Category, request.DurationMinutes, student.HasPenalty))
            .Returns(270);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var service = CreateService();

        var result = await service.MakeBookingAsync(request);

        result.Should().NotBeNull();
        result.StudentId.Should().Be(student.Id);
        result.LecturertId.Should().Be(lecturer.Id);
        result.Priority.Should().Be(270);
        result.Status.Should().Be(BookingStatus.Pending);

        _consultationRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Consultation>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task MakeBookingAsync_ShouldThrow_WhenUserIsNotAuthenticated()
    {
        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns((string?)null);

        var service = CreateService();

        var request = new BookingRequest();

        var act = async () => await service.MakeBookingAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User is not authenticated.");
    }

    [Fact]
    public async Task MakeBookingAsync_ShouldThrow_WhenStudentProfileNotFound()
    {
        var userId = "student-user-id";

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(userId);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(userId))
            .ReturnsAsync((Student?)null);

        var service = CreateService();

        var request = new BookingRequest();

        var act = async () => await service.MakeBookingAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Student profile not found.");
    }
}