namespace ConsultationBookingSystem.Application.Booking.Common;

public record MarkAbsentResult(
    string Email,
    string FullName,
    int Priority,
    bool HasPenalty);


