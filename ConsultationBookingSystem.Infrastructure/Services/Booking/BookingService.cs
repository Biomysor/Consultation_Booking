using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.Infrastructure.Services.Booking;

public class BookingService : IBookingService
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IConsultationRepository _consultationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICountPriorityService _countPriorityService;
    private readonly ICurrentUserService _currentUserService;
    private readonly IUserLookupService _userLookupService;

    public BookingService(ICountPriorityService countPriorityService, 
        AppDbContext context, 
        IStudentRepository studentRepository, 
        ILecturerRepository lecturerRepository, 
        IConsultationRepository consultationRepository, 
        IUnitOfWork unitOfWork, ICurrentUserService currentUserService, IUserLookupService userLookupService)
    {
        _countPriorityService = countPriorityService;
        _studentRepository = studentRepository;
        _lecturerRepository = lecturerRepository;
        _consultationRepository = consultationRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _userLookupService = userLookupService;
    }

    public async Task<BookingResult> MakeBookingAsync(BookingRequest request)
    {
        var studentUserId  = _currentUserService.GetUserId();

        if (string.IsNullOrWhiteSpace(studentUserId))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }
        
        var student = await _studentRepository.GetByUserIdAsync(studentUserId);

        if (student is null)
        {
            throw new InvalidOperationException("Student profile not found.");
        }

        var lecturer = await _lecturerRepository.GetByEmailAsync(request.LecturerEmail);
        
        if (lecturer is null)
        {
            throw new InvalidOperationException("not found");
        }

        var priority = _countPriorityService.CountPriority(request.Category, request.DurationMinutes, student.HasPenalty);

        var consultation = new Consultation
        {
            Id = Guid.NewGuid(),
            StudentId = student.Id,
            LecturerId = lecturer.Id,
            ConsultationDate =  request.ConsultationDate,
            DurationMinutes = request.DurationMinutes,
            Category = request.Category,
            Status = BookingStatus.Pending,
            Priority = priority,
            CreatedAt = DateTime.UtcNow
        };

        await _consultationRepository.AddAsync(consultation);
        await _unitOfWork.SaveChangesAsync();

        return new BookingResult
        {
            Id = consultation.Id,
            StudentId = consultation.StudentId,
            LecturertId = consultation.LecturerId,
            ConsultationDate = consultation.ConsultationDate,
            DurationMinutes = consultation.DurationMinutes,
            Category = consultation.Category,
            Status = consultation.Status,
            Priority = consultation.Priority
        };
    }

    public async Task<MarkAbsentResult> MarkAbsentAsync(MarkAbsentRequest request)
{
    var lecturerUserId = _currentUserService.GetUserId();

    if (string.IsNullOrWhiteSpace(lecturerUserId))
    {
        throw new InvalidOperationException("User is not authenticated.");
    }

    if (string.IsNullOrWhiteSpace(request.StudentEmail))
    {
        throw new InvalidOperationException("Student email is required.");
    }

    var lecturer = await _lecturerRepository.GetByUserIdAsync(lecturerUserId);

    if (lecturer is null)
    {
        throw new InvalidOperationException("Lecturer profile not found.");
    }

    var studentUser = await _userLookupService.GetByEmailAsync(request.StudentEmail);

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
        request.ConsultationDate);

    if (consultation is null)
    {
        throw new InvalidOperationException("Consultation not found.");
    }

    if (consultation.Status == BookingStatus.Absent)
    {
        throw new InvalidOperationException("Student is already marked as absent.");
    }

    if (consultation.Status == BookingStatus.Cancelled)
    {
        throw new InvalidOperationException("Cancelled consultation cannot be marked as absent.");
    }

    consultation.Status = BookingStatus.Absent;

    consultation.Priority = 0;

    student.HasPenalty = true;
    student.AbsenceCount++;

    await _unitOfWork.SaveChangesAsync();

    return new MarkAbsentResult
    {
        Email = studentUser.Email,
        FullName = studentUser.FullName,
        Priority = consultation.Priority,
        HasPenalty = student.HasPenalty
    };
}

    public async Task<List<LecturerBookingResponse>> GetAllLecturersAsync()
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

        var consultations = await _consultationRepository
            .GetByLecturerIdOrderedByPriorityAsync(lecturer.Id);

        var result = new List<LecturerBookingResponse>();

        foreach (var consultation in consultations)
        {
            var student = await _studentRepository.GetByIdAsync(consultation.StudentId);

            if (student is null)
            {
                continue;
            }

            var studentUser = await _userLookupService.GetByUserIdAsync(student.UserId);

            result.Add(new LecturerBookingResponse
            {
                ConsultationId = consultation.Id,
                StudentEmail = studentUser?.Email ?? string.Empty,
                StudentFullName = studentUser?.FullName ?? string.Empty,
                ConsultationDate = consultation.ConsultationDate,
                DurationMinutes = consultation.DurationMinutes,
                Category = consultation.Category,
                Status = consultation.Status,
                Priority = consultation.Priority
            });
        }

        return result;
    }
}