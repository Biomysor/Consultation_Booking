using ConsultationBookingSystem.Application.Authentication.User;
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

public class BookingServiceGetLecturerBookingsTests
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
    public async Task GetAllLecturersAsync_ShouldReturnLecturerBookings_WhenLecturerExists()
    {
        var lecturerUserId = "lecturer-user-id";

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = lecturerUserId,
            Department = "Computer Science"
        };

        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = "student-user-id",
            GroupName = "IC-33"
        };

        var consultation = new Consultation
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            LecturerId = lecturer.Id,
            ConsultationDate = new DateOnly(2026, 5, 14),
            DurationMinutes = 30,
            Category = ConsultationCategory.LabPassing,
            Status = BookingStatus.Pending,
            Priority = 270
        };

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(lecturerUserId);

        _lecturerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(lecturerUserId))
            .ReturnsAsync(lecturer);

        _consultationRepositoryMock
            .Setup(x => x.GetByLecturerIdOrderedByPriorityAsync(lecturer.Id))
            .ReturnsAsync(new List<Consultation> { consultation });

        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(student.Id))
            .ReturnsAsync(student);

        _userLookupServiceMock
            .Setup(x => x.GetByUserIdAsync(student.UserId))
            .ReturnsAsync(new UserLookupResult
            {
                UserId = student.UserId,
                Email = "student@test.com",
                FullName = "Student Test"
            });

        var service = CreateService();

        var result = await service.GetAllLecturersAsync();

        result.Should().HaveCount(1);
        result[0].ConsultationId.Should().Be(consultation.Id);
        result[0].StudentEmail.Should().Be("student@test.com");
        result[0].StudentFullName.Should().Be("Student Test");
        result[0].Priority.Should().Be(270);
    }

    [Fact]
    public async Task GetAllLecturersAsync_ShouldThrow_WhenUserIsNotAuthenticated()
    {
        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns((string?)null);

        var service = CreateService();

        var act = async () => await service.GetAllLecturersAsync();

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User is not authenticated.");
    }

    [Fact]
    public async Task GetAllLecturersAsync_ShouldThrow_WhenLecturerProfileNotFound()
    {
        var lecturerUserId = "lecturer-user-id";

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(lecturerUserId);

        _lecturerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(lecturerUserId))
            .ReturnsAsync((Lecturer?)null);

        var service = CreateService();

        var act = async () => await service.GetAllLecturersAsync();

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Lecturer profile not found.");
    }
}