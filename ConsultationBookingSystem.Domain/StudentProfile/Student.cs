using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Domain.StudentProfile;

public class Student
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string GroupName { get; set; } = string.Empty;

    public int AbsenceCount { get; set; }

    public bool HasPenalty { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Consultation> Bookings { get; set; } = new List<Consultation>();
}