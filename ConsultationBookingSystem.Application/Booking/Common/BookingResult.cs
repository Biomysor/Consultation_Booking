using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Booking.Common;

public record BookingResult(
    Guid Id,
    Guid StudentId,
    Guid LecturerId,
    DateOnly ConsultationDate,
    int DurationMinutes,
    ConsultationCategory Category,
    BookingStatus Status,
    int Priority);

