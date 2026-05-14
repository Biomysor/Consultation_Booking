using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking;

public class BookingRequest
{
    public string LecturerEmail { get; set; } = string.Empty;
    
    public DateOnly ConsultationDate { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ConsultationCategory Category { get; set; }
}