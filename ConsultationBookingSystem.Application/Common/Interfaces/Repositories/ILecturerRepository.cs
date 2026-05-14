using ConsultationBookingSystem.Domain.LecturerProfile;

namespace ConsultationBookingSystem.Application.Interfaces.Repositories;

public interface ILecturerRepository
{
    Task<Lecturer?> GetByIdAsync(Guid id);
    Task<Lecturer?> GetByUserIdAsync(string userId);
    Task<Lecturer?> GetByEmailAsync(string email);
    Task AddAsync(Lecturer lecturer);
}