using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Application.Common.Interfaces.Services.Cache;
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
    private readonly ICacheService _cacheService;

    public LecturerBookingQueryHandler(ICurrentUserService currentUserService, ILecturerRepository lecturerRepository,
        IStudentRepository studentRepository, IUserLookupService userLookupService,
        IConsultationRepository consultationRepository, ICacheService cacheService)
    {
        _currentUserService = currentUserService;
        _lecturerRepository = lecturerRepository;
        _studentRepository = studentRepository;
        _userLookupService = userLookupService;
        _consultationRepository = consultationRepository;
        _cacheService = cacheService;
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
        var cacheKey = $"lecturer-bookings:{lecturer.Id}";

        var cachedBookings = await _cacheService.GetAsync<List<LecturerBookingResult>>(
            cacheKey,
            cancellationToken);

        if (cachedBookings is not null)
        {
            return cachedBookings;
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
        
        await _cacheService.SetAsync(
            cacheKey,
            result,
            TimeSpan.FromMinutes(2),
            cancellationToken);
        
        return result;
    }
}