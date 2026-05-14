using Ardalis.Specification;
using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Specifications.Consultations;

public class LecturerBookingsByPrioritySpecification : Specification<Consultation>
{
    public LecturerBookingsByPrioritySpecification(Guid lecturerId)
    {
        Query
            .AsNoTracking()
            .Where(c => c.LecturerId == lecturerId)
            .OrderByDescending(c => c.Priority)
            .ThenBy(c => c.ConsultationDate)
            .ThenBy(c => c.DurationMinutes);
    }
}