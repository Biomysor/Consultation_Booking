using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Application.Specifications.Consultations;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Query;

public class LecturerBookingQueryHandler : IRequestHandler<LecturerBookingQuery, List<LecturerBookingResult>>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IConsultationRepository _consultationRepository;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserLookupService _userLookupService;

    public LecturerBookingQueryHandler(ICurrentUserService currentUserService, ILecturerRepository lecturerRepository,
        IStudentRepository studentRepository, IUserLookupService userLookupService,
        IConsultationRepository consultationRepository)
    {
        _currentUserService = currentUserService;
        _lecturerRepository = lecturerRepository;
        _studentRepository = studentRepository;
        _userLookupService = userLookupService;
        _consultationRepository = consultationRepository;
    }

    public async Task<List<LecturerBookingResult>> Handle(LecturerBookingQuery request,
        CancellationToken cancellationToken)
    {
        var lecturerUserId = _currentUserService.GetUserId();

        if (string.IsNullOrWhiteSpace(lecturerUserId))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        var lecturer = await _lecturerRepository.GetByUserIdAsync(lecturerUserId);

        if (lecturer is null)
        {
            throw new InvalidOperationException("Lecturer profile not found.");
        }

        var specification = new LecturerBookingsByPrioritySpecification(lecturer.Id);

        var consultations = await _consultationRepository.ListAsync(specification);

        var result = new List<LecturerBookingResult>();

        foreach (var consultation in consultations)
        {
            var student = await _studentRepository.GetByIdAsync(consultation.StudentId);

            if (student is null)
            {
                continue;
            }

            var studentUser = await _userLookupService.GetByUserIdAsync(student.UserId);

            result.Add(new LecturerBookingResult
            (
                consultation.Id,
                studentUser?.Email ?? string.Empty,
                studentUser?.FullName ?? string.Empty,
                consultation.ConsultationDate,
                consultation.DurationMinutes,
                consultation.Category,
                consultation.Status,
                consultation.Priority
            ));
        }

        return result;
    }
}