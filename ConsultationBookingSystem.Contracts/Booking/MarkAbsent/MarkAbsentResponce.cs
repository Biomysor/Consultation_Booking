namespace ConsultationBookingSystem.Contracts.Booking.MarkAbsent;

public class MarkAbsentResponce
{
    public string Email { get; set; } = string.Empty;

    public string FullName { get; set; } = string.Empty;

    public int Priority { get; set; }

    public bool HasPenalty { get; set; }
}