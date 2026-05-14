using ConsultationBookingSystem.Domain.Common;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;

namespace ConsultationBookingSystem.Domain.ConsultationBooking;

public class Consultation : AggregateRoot<Guid>
{
    public Guid StudentId { get; private set; }

    public Student Student { get; private set; } = null!;

    public Guid LecturerId { get; private set; }

    public Lecturer Lecturer { get; private set; } = null!;

    public DateOnly ConsultationDate { get; private set; }

    public int DurationMinutes { get; private set; }

    public ConsultationCategory Category { get; private set; }

    public BookingStatus Status { get; private set; }

    public int Priority { get; private set; }

    public DateTime CreatedAt { get; private set; }

    private Consultation()
    {
    }

    private Consultation(
        Guid id,
        Guid studentId,
        Guid lecturerId,
        DateOnly consultationDate,
        int durationMinutes,
        ConsultationCategory category,
        int priority)
        : base(id)
    {
        StudentId = studentId;
        LecturerId = lecturerId;
        ConsultationDate = consultationDate;
        DurationMinutes = durationMinutes;
        Category = category;
        Status = BookingStatus.Pending;
        Priority = priority;
        CreatedAt = DateTime.UtcNow;
    }

    public static Consultation Create(
        Guid studentId,
        Guid lecturerId,
        DateOnly consultationDate,
        int durationMinutes,
        ConsultationCategory category,
        int priority)
    {
        if (studentId == Guid.Empty)
        {
            throw new InvalidOperationException("Student id is required.");
        }

        if (lecturerId == Guid.Empty)
        {
            throw new InvalidOperationException("Lecturer id is required.");
        }

        if (durationMinutes <= 0)
        {
            throw new InvalidOperationException("Duration must be greater than zero.");
        }

        if (priority < 0)
        {
            throw new InvalidOperationException("Priority cannot be negative.");
        }

        return new Consultation(
            Guid.NewGuid(),
            studentId,
            lecturerId,
            consultationDate,
            durationMinutes,
            category,
            priority);
    }

    public void MarkAbsent()
    {
        if (Status == BookingStatus.Absent)
        {
            throw new InvalidOperationException("Student is already marked as absent.");
        }

        if (Status == BookingStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled consultation cannot be marked as absent.");
        }

        Status = BookingStatus.Absent;
        Priority = 0;
    }

    public void Cancel()
    {
        if (Status == BookingStatus.Absent)
        {
            throw new InvalidOperationException("Absent consultation cannot be cancelled.");
        }

        Status = BookingStatus.Cancelled;
    }

    public void Complete()
    {
        if (Status == BookingStatus.Cancelled)
        {
            throw new InvalidOperationException("Cancelled consultation cannot be completed.");
        }

        if (Status == BookingStatus.Absent)
        {
            throw new InvalidOperationException("Absent consultation cannot be completed.");
        }

        Status = BookingStatus.Completed;
    }
}