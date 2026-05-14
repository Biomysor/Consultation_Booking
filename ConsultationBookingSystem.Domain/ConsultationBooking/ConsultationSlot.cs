using ConsultationBookingSystem.Domain.Common;
using ConsultationBookingSystem.Domain.LecturerProfile;

namespace ConsultationBookingSystem.Domain.ConsultationBooking;

public class ConsultationSlot : Entity<Guid>
{
    public Guid LecturerId { get; private set; }

    public Lecturer Lecturer { get; private set; } = null!;

    public DateOnly Date { get; private set; }

    public TimeOnly StartTime { get; private set; }

    public TimeOnly EndTime { get; private set; }

    public bool IsAvailable { get; private set; }

    private ConsultationSlot()
    {
    }

    private ConsultationSlot(
        Guid id,
        Guid lecturerId,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime)
        : base(id)
    {
        LecturerId = lecturerId;
        Date = date;
        StartTime = startTime;
        EndTime = endTime;
        IsAvailable = true;
    }

    public static ConsultationSlot Create(
        Guid lecturerId,
        DateOnly date,
        TimeOnly startTime,
        TimeOnly endTime)
    {
        if (lecturerId == Guid.Empty)
        {
            throw new InvalidOperationException("Lecturer id is required.");
        }

        if (endTime <= startTime)
        {
            throw new InvalidOperationException("End time must be greater than start time.");
        }

        return new ConsultationSlot(
            Guid.NewGuid(),
            lecturerId,
            date,
            startTime,
            endTime);
    }

    public void Reserve()
    {
        if (!IsAvailable)
        {
            throw new InvalidOperationException("Consultation slot is already reserved.");
        }

        IsAvailable = false;
    }

    public void Release()
    {
        IsAvailable = true;
    }
}