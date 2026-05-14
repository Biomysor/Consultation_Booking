using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Application.Common.Interfaces.Services.Cache;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Command.MarkAbsent;

public class MarkAbsentCommandHandler : IRequestHandler<MarkAbsentCommand, MarkAbsentResult>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IConsultationRepository _consultationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserLookupService _userLookupService;
    private readonly ICacheService _cacheService;

    public MarkAbsentCommandHandler(
        ICurrentUserService currentUserService,
        ILecturerRepository lecturerRepository,
        IUserLookupService userLookupService,
        IStudentRepository studentRepository,
        IConsultationRepository consultationRepository,
        IUnitOfWork unitOfWork, ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _lecturerRepository = lecturerRepository;
        _userLookupService = userLookupService;
        _studentRepository = studentRepository;
        _consultationRepository = consultationRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
    }

    public async Task<MarkAbsentResult> Handle(
        MarkAbsentCommand command,
        CancellationToken cancellationToken)
    {
        var lecturerUserId = _currentUserService.GetUserId();

        if (string.IsNullOrWhiteSpace(lecturerUserId))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        if (string.IsNullOrWhiteSpace(command.StudentEmail))
        {
            throw new InvalidOperationException("Student email is required.");
        }

        var lecturer = await _lecturerRepository.GetByUserIdAsync(lecturerUserId);

        if (lecturer is null)
        {
            throw new InvalidOperationException("Lecturer profile not found.");
        }

        var studentUser = await _userLookupService.GetByEmailAsync(command.StudentEmail);

        if (studentUser is null)
        {
            throw new InvalidOperationException("Student user not found.");
        }

        var student = await _studentRepository.GetByUserIdAsync(studentUser.UserId);

        if (student is null)
        {
            throw new InvalidOperationException("Student profile not found.");
        }

        var consultation = await _consultationRepository.GetByStudentLecturerAndDateAsync(
            student.Id,
            lecturer.Id,
            command.ConsultationDate);

        if (consultation is null)
        {
            throw new InvalidOperationException("Consultation not found.");
        }

        consultation.MarkAbsent();
        student.ApplyPenalty();

        await _unitOfWork.SaveChangesAsync();
        
        await _cacheService.RemoveAsync(
            $"lecturer-bookings:{lecturer.Id}",
            cancellationToken);

        return new MarkAbsentResult(
            studentUser.Email,
            studentUser.FullName,
            consultation.Priority,
            student.HasPenalty);
    }
}