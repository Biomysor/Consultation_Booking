using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Contracts.Booking.MakeBooking;

public class BookingRequest
{
    public string LecturerEmail { get; set; } = string.Empty;
    
    public DateOnly ConsultationDate { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ConsultationCategory Category { get; set; }
}