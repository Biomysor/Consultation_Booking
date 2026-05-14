using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Infrastructure.Services.Booking;

public class CountPriorityService : ICountPriorityService
{
    public int CountPriority(ConsultationCategory category, int durationMinutes, bool hasPenalty)
    {
        if (hasPenalty)
        {
            return 0;
        }

        var categoryPriotity = category switch
        {
            ConsultationCategory.LabPassing => 300,
            ConsultationCategory.LabCodeReview => 200,
            ConsultationCategory.Theory => 100,
            _ => 0
        };
        
        return  categoryPriotity - durationMinutes;
    }
}