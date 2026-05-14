using ConsultationBookingSystem.Domain.Common;
using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Domain.StudentProfile;

public class Student : Entity<Guid>
{
    private readonly List<Consultation> _bookings = new();

    public string UserId { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public string GroupName { get; private set; } = string.Empty;

    public int AbsenceCount { get; private set; }

    public bool HasPenalty { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public IReadOnlyCollection<Consultation> Bookings => _bookings.AsReadOnly();

    private Student()
    {
    }

    private Student(
        Guid id,
        string userId,
        string groupName)
        : base(id)
    {
        UserId = userId;
        GroupName = groupName;
        AbsenceCount = 0;
        HasPenalty = false;
        CreatedAt = DateTime.UtcNow;
    }

    public static Student Create(
        string userId,
        string groupName)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("User id is required.");
        }

        if (string.IsNullOrWhiteSpace(groupName))
        {
            throw new InvalidOperationException("Group name is required.");
        }

        return new Student(
            Guid.NewGuid(),
            userId,
            groupName);
    }

    public void ApplyPenalty()
    {
        HasPenalty = true;
        AbsenceCount++;
    }

    public void RemovePenalty()
    {
        HasPenalty = false;
    }
}