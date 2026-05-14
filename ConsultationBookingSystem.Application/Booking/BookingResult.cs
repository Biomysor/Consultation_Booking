using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking;

public class BookingResult
{
    public Guid Id { get; set; }
    
    public Guid StudentId { get; set; }
    
    public Guid LecturertId { get; set; }
    
    public DateTime ConsultationDate { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ConsultationCategory Category { get; set; }
    
    public BookingStatus Status { get; set; }
    
    public int Priority { get; set; }
}