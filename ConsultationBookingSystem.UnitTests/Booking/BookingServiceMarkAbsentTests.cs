using ConsultationBookingSystem.Application.Authentication.User;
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

public class BookingServiceMarkAbsentTests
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
    public async Task MarkAbsentAsync_ShouldMarkStudentAbsent_WhenDataIsValid()
    {
        var lecturerUserId = "lecturer-user-id";
        var studentUserId = "student-user-id";

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = lecturerUserId,
            Department = "Computer Science"
        };

        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = studentUserId,
            GroupName = "IC-33",
            HasPenalty = false,
            AbsenceCount = 0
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
            Priority = 270,
            CreatedAt = DateTime.UtcNow
        };

        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        var studentUser = new UserLookupResult
        {
            UserId = studentUserId,
            Email = "student@test.com",
            FullName = "Student Test"
        };

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(lecturerUserId);

        _lecturerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(lecturerUserId))
            .ReturnsAsync(lecturer);

        _userLookupServiceMock
            .Setup(x => x.GetByEmailAsync(request.StudentEmail))
            .ReturnsAsync(studentUser);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(studentUserId))
            .ReturnsAsync(student);

        _consultationRepositoryMock
            .Setup(x => x.GetByStudentLecturerAndDateAsync(
                student.Id,
                lecturer.Id,
                request.ConsultationDate))
            .ReturnsAsync(consultation);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var service = CreateService();

        var result = await service.MarkAbsentAsync(request);

        consultation.Status.Should().Be(BookingStatus.Absent);
        consultation.Priority.Should().Be(0);
        student.HasPenalty.Should().BeTrue();
        student.AbsenceCount.Should().Be(1);

        result.Email.Should().Be("student@test.com");
        result.FullName.Should().Be("Student Test");
        result.Priority.Should().Be(0);
        result.HasPenalty.Should().BeTrue();

        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task MarkAbsentAsync_ShouldThrow_WhenUserIsNotAuthenticated()
    {
        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns((string?)null);

        var service = CreateService();

        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        var act = async () => await service.MarkAbsentAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User is not authenticated.");
    }

    [Fact]
    public async Task MarkAbsentAsync_ShouldThrow_WhenStudentEmailIsEmpty()
    {
        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns("lecturer-user-id");

        var service = CreateService();

        var request = new MarkAbsentRequest
        {
            StudentEmail = "",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        var act = async () => await service.MarkAbsentAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Student email is required.");
    }

    [Fact]
    public async Task MarkAbsentAsync_ShouldThrow_WhenLecturerProfileNotFound()
    {
        var lecturerUserId = "lecturer-user-id";

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(lecturerUserId);

        _lecturerRepositoryMock
            .Setup(x => x.GetByUserIdAsync(lecturerUserId))
            .ReturnsAsync((Lecturer?)null);

        var service = CreateService();

        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        var act = async () => await service.MarkAbsentAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Lecturer profile not found.");
    }

    [Fact]
    public async Task MarkAbsentAsync_ShouldThrow_WhenConsultationAlreadyAbsent()
    {
        var lecturerUserId = "lecturer-user-id";
        var studentUserId = "student-user-id";

        var lecturer = new Lecturer
        {
            Id = Guid.NewGuid(),
            UserId = lecturerUserId,
            Department = "Computer Science"
        };

        var student = new Student
        {
            Id = Guid.NewGuid(),
            UserId = studentUserId,
            GroupName = "IC-33"
        };

        var consultation = new Consultation
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            LecturerId = lecturer.Id,
            ConsultationDate = new DateOnly(2026, 5, 14),
            Status = BookingStatus.Absent,
            Priority = 0
        };

        var request = new MarkAbsentRequest
        {
            StudentEmail = "student@test.com",
            ConsultationDate = new DateOnly(2026, 5, 14)
        };

        _currentUserServiceMock.Setup(x => x.GetUserId()).Returns(lecturerUserId);
        _lecturerRepositoryMock.Setup(x => x.GetByUserIdAsync(lecturerUserId)).ReturnsAsync(lecturer);

        _userLookupServiceMock
            .Setup(x => x.GetByEmailAsync(request.StudentEmail))
            .ReturnsAsync(new UserLookupResult
            {
                UserId = studentUserId,
                Email = "student@test.com",
                FullName = "Student Test"
            });

        _studentRepositoryMock.Setup(x => x.GetByUserIdAsync(studentUserId)).ReturnsAsync(student);

        _consultationRepositoryMock
            .Setup(x => x.GetByStudentLecturerAndDateAsync(student.Id, lecturer.Id, request.ConsultationDate))
            .ReturnsAsync(consultation);

        var service = CreateService();

        var act = async () => await service.MarkAbsentAsync(request);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Student is already marked as absent.");
    } 
}