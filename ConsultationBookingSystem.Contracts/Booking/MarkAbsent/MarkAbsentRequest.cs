namespace ConsultationBookingSystem.Contracts.Booking.MarkAbsent;

public class MarkAbsentRequest
{
    public string StudentEmail { get; set; } = string.Empty;

    public DateOnly ConsultationDate { get; set; }
}