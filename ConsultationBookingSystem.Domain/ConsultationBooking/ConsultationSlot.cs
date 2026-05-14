using ConsultationBookingSystem.Domain.LecturerProfile;

namespace ConsultationBookingSystem.Domain.ConsultationBooking;

public class ConsultationSlot
{
    public Guid Id { get; set; }

    public Guid LecturerId { get; set; }

    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public bool IsAvailable { get; set; } = true;

    public Lecturer? Lecturer { get; set; }
}