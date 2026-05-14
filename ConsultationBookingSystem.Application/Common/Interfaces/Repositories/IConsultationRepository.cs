using Ardalis.Specification;
using ConsultationBookingSystem.Domain.ConsultationBooking;

namespace ConsultationBookingSystem.Application.Interfaces.Repositories;

public interface IConsultationRepository
{
    Task AddAsync(Consultation consultation);
    Task<Consultation?> GetByStudentLecturerAndDateAsync(
        Guid studentId,
        Guid lecturerId,
        DateOnly consultationDate);
    Task<List<Consultation>> ListAsync(
        ISpecification<Consultation> specification);
}