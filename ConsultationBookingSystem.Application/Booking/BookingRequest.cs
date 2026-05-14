using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking;

public class BookingRequest
{
    public Guid StudentId { get; set; }
    
    public Guid LecturertId { get; set; }
    
    public DateTime ConsultationDate { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ConsultationCategory Category { get; set; }
}