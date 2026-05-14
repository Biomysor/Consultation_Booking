using ConsultationBookingSystem.Domain.Common;
using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Domain.LecturerProfile;

public class Lecturer : Entity<Guid>
{
    private readonly List<Consultation> _bookings = new();
    private readonly List<ConsultationSlot> _slots = new();

    public string UserId { get; private set; } = string.Empty;

    public string FullName { get; private set; } = string.Empty;

    public string Department { get; private set; } = string.Empty;

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public IReadOnlyCollection<Consultation> Bookings => _bookings.AsReadOnly();

    public IReadOnlyCollection<ConsultationSlot> Slots => _slots.AsReadOnly();

    private Lecturer()
    {
    }

    private Lecturer(
        Guid id,
        string userId,
        string department)
        : base(id)
    {
        UserId = userId;
        Department = department;
        CreatedAt = DateTime.UtcNow;
    }

    public static Lecturer Create(
        string userId,
        string department)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            throw new InvalidOperationException("User id is required.");
        }

        if (string.IsNullOrWhiteSpace(department))
        {
            throw new InvalidOperationException("Department is required.");
        }

        return new Lecturer(
            Guid.NewGuid(),
            userId,
            department);
    }
}