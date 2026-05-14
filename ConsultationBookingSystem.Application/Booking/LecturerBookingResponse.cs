using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking;

public class LecturerBookingResponse
{
    public Guid ConsultationId { get; set; }

    public string StudentEmail { get; set; } = string.Empty;

    public string StudentFullName { get; set; } = string.Empty;

    public DateOnly ConsultationDate { get; set; }

    public int DurationMinutes { get; set; }

    public ConsultationCategory Category { get; set; }

    public BookingStatus Status { get; set; }

    public int Priority { get; set; }
}