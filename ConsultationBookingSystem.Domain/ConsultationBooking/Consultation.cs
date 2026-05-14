using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;

namespace ConsultationBookingSystem.Domain.ConsultationBooking;

public class Consultation
{
    public Guid Id { get; set; }

    public Guid StudentId { get; set; }

    public Guid LecturerId { get; set; }

    public DateOnly ConsultationDate { get; set; }

    public int DurationMinutes { get; set; }

    public ConsultationCategory Category { get; set; }

    public BookingStatus Status { get; set; }

    public int Priority { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Student? Student { get; set; }

    public Lecturer? Lecturer { get; set; }
}