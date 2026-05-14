using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;

namespace ConsultationBookingSystem.Application.Interfaces.Repositories;

public interface IStudentRepository
{
    Task<Student?> GetByIdAsync(Guid id);
    Task<Student?> GetByEmailAsync(string email);
    Task<Student?> GetByUserIdAsync(string userId);
    Task AddAsync(Student student);
}