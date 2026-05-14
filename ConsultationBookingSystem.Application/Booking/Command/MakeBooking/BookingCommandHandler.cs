using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Application.Common.Interfaces.Services.Cache;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Interfaces.Services.User;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Command.MakeBooking;

public class BookingCommandHandler : IRequestHandler<BookingCommand, BookingResult>
{
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IConsultationRepository _consultationRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICountPriorityService _countPriorityService;
    private readonly ICurrentUserService _currentUserService;
    private readonly  ICacheService _cacheService;

    public BookingCommandHandler(IStudentRepository studentRepository, ILecturerRepository lecturerRepository,
        IConsultationRepository consultationRepository, ICountPriorityService countPriorityService,
        IUnitOfWork unitOfWork, ICurrentUserService currentUserService, ICacheService cacheService)
    {
        _studentRepository = studentRepository;
        _lecturerRepository = lecturerRepository;
        _consultationRepository = consultationRepository;
        _countPriorityService = countPriorityService;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _cacheService = cacheService;
    }

    public async Task<BookingResult> Handle(BookingCommand command, CancellationToken cancellationToken)
    {
        var studentUserId = _currentUserService.GetUserId();

        if (string.IsNullOrWhiteSpace(studentUserId))
        {
            throw new InvalidOperationException("User is not authenticated.");
        }

        var student = await _studentRepository.GetByUserIdAsync(studentUserId);

        if (student is null)
        {
            throw new InvalidOperationException("Student profile not found.");
        }

        var lecturer = await _lecturerRepository.GetByEmailAsync(command.LecturerEmail);

        if (lecturer is null)
        {
            throw new InvalidOperationException("Lecturer profile not found.");
        }

        var priority = _countPriorityService.CountPriority(
            command.Category,
            command.DurationMinutes,
            student.HasPenalty);

        var consultation = Consultation.Create(
            student.Id,
            lecturer.Id,
            command.ConsultationDate,
            command.DurationMinutes,
            command.Category,
            priority);

        await _consultationRepository.AddAsync(consultation);
        await _unitOfWork.SaveChangesAsync();
        
        await _cacheService.RemoveAsync(
            $"lecturer-bookings:{lecturer.Id}",
            cancellationToken);

        return new BookingResult(
            consultation.Id,
            consultation.StudentId,
            consultation.LecturerId,
            consultation.ConsultationDate,
            consultation.DurationMinutes,
            consultation.Category,
            consultation.Status,
            consultation.Priority);
    }
}