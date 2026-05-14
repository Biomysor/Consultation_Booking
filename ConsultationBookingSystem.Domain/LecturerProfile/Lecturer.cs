using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Domain.LecturerProfile;

public class Lecturer
{
    public Guid Id { get; set; }

    public string UserId { get; set; } = string.Empty;

    public string Department { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public ICollection<Consultation> Bookings { get; set; } = new List<Consultation>();

    public ICollection<ConsultationSlot> Slots { get; set; } = new List<ConsultationSlot>();
}