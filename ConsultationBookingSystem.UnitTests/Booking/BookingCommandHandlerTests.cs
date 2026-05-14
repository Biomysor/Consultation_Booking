using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Booking.Command.MakeBooking;
using ConsultationBookingSystem.Application.Common.Interfaces.Services.Cache;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Contracts.Booking;
using ConsultationBookingSystem.Contracts.Booking.MakeBooking;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Infrastructure.Services.Booking;
using FluentAssertions;
using Moq;

namespace ConsultationBookingSystem.UnitTests;

public class BookingCommandHandlerTests
{
    private readonly Mock<IStudentRepository> _studentRepositoryMock = new();
    private readonly Mock<ILecturerRepository> _lecturerRepositoryMock = new();
    private readonly Mock<IConsultationRepository> _consultationRepositoryMock = new();
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<ICountPriorityService> _countPriorityServiceMock = new();
    private readonly Mock<ICurrentUserService> _currentUserServiceMock = new();
    private readonly Mock<ICacheService> _cacheServiceMock = new();

    private BookingCommandHandler CreateHandler()
    {
        return new BookingCommandHandler(
            _studentRepositoryMock.Object,
            _lecturerRepositoryMock.Object,
            _consultationRepositoryMock.Object,
            _countPriorityServiceMock.Object,
            _unitOfWorkMock.Object,
            _currentUserServiceMock.Object,
            _cacheServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateBooking_WhenDataIsValid()
    {
        var studentUserId = "student-user-id";

        var student = Student.Create(
            "student-user-id",
            "IC-33");

        var lecturer = Lecturer.Create(
            "lecturer-user-id",
            "Computer Science");

        var command = new BookingCommand(
            "lecturer@test.com",
            new DateOnly(2026, 5, 14),
            30,
            ConsultationCategory.LabPassing);

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(studentUserId);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(studentUserId))
            .ReturnsAsync(student);

        _lecturerRepositoryMock
            .Setup(x => x.GetByEmailAsync(command.LecturerEmail))
            .ReturnsAsync(lecturer);

        _countPriorityServiceMock
            .Setup(x => x.CountPriority(
                command.Category,
                command.DurationMinutes,
                student.HasPenalty))
            .Returns(270);

        _unitOfWorkMock
            .Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var handler = CreateHandler();

        var result = await handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.StudentId.Should().Be(student.Id);
        result.LecturerId.Should().Be(lecturer.Id);
        result.Priority.Should().Be(270);
        result.Status.Should().Be(BookingStatus.Pending);

        _consultationRepositoryMock.Verify(
            x => x.AddAsync(It.IsAny<Consultation>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            x => x.SaveChangesAsync(),
            Times.Once);
        
        _cacheServiceMock.Verify(
            x => x.RemoveAsync(
                $"lecturer-bookings:{lecturer.Id}",
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenUserIsNotAuthenticated()
    {
        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns((string?)null);

        var command = new BookingCommand(
            "lecturer@test.com",
            new DateOnly(2026, 5, 14),
            30,
            ConsultationCategory.Theory);

        var handler = CreateHandler();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("User is not authenticated.");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenStudentProfileNotFound()
    {
        var studentUserId = "student-user-id";

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(studentUserId);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(studentUserId))
            .ReturnsAsync((Student?)null);

        var command = new BookingCommand(
            "lecturer@test.com",
            new DateOnly(2026, 5, 14),
            30,
            ConsultationCategory.Theory);

        var handler = CreateHandler();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Student profile not found.");
    }

    [Fact]
    public async Task Handle_ShouldThrow_WhenLecturerProfileNotFound()
    {
        var studentUserId = "student-user-id";

        var student = Student.Create(
            "student-user-id",
            "IC-33");

        _currentUserServiceMock
            .Setup(x => x.GetUserId())
            .Returns(studentUserId);

        _studentRepositoryMock
            .Setup(x => x.GetByUserIdAsync(studentUserId))
            .ReturnsAsync(student);

        _lecturerRepositoryMock
            .Setup(x => x.GetByEmailAsync("missing@test.com"))
            .ReturnsAsync((Lecturer?)null);

        var command = new BookingCommand(
            "missing@test.com",
            new DateOnly(2026, 5, 14),
            30,
            ConsultationCategory.Theory);

        var handler = CreateHandler();

        var act = async () => await handler.Handle(command, CancellationToken.None);

        await act.Should()
            .ThrowAsync<InvalidOperationException>()
            .WithMessage("Lecturer profile not found.");
    }
}