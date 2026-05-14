namespace ConsultationBookingSystem.Application.Booking;

public class MarkAbsentRequest
{
    public string StudentEmail { get; set; } = string.Empty;

    public DateTime ConsultationDate { get; set; }
}