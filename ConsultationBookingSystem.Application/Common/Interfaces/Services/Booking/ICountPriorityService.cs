using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Interfaces.Booking;

public interface ICountPriorityService
{
    int CountPriority(ConsultationCategory category, int durationMinutes, bool hasPenalty);
} 