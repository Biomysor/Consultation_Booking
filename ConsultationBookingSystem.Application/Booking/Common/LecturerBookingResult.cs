using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking.Common;

public record LecturerBookingResult(
    Guid Id,
    string StudentEmail,
    string StudentFullName,
    DateOnly ConsultationDate,
    int DurationMinutes,
    ConsultationCategory Category,
    BookingStatus Status,
    int Priority);

