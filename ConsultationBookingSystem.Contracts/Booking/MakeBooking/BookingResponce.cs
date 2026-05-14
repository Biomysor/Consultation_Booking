using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Contracts.Booking.MakeBooking;

public class BookingResponce
{
    public Guid Id { get; set; }
    
    public Guid StudentId { get; set; }
    
    public Guid LecturertId { get; set; }
    
    public DateOnly ConsultationDate { get; set; }
    
    public int DurationMinutes { get; set; }
    
    public ConsultationCategory Category { get; set; }
    
    public BookingStatus Status { get; set; }
    
    public int Priority { get; set; }
}