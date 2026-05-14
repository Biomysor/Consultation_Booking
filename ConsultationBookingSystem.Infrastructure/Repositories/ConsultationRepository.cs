using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.Infrastructure.Repositories;

public class ConsultationRepository : IConsultationRepository
{
    private readonly AppDbContext _dbContext;

    public ConsultationRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task AddAsync(Consultation consultation)
    {
        await _dbContext.Consultations.AddAsync(consultation);
    }

    public async Task<Consultation?> GetByStudentLecturerAndDateAsync(
        Guid studentId,
        Guid lecturerId,
        DateTime consultationDate)
    {
        return await _dbContext.Consultations
            .FirstOrDefaultAsync(consultation =>
                consultation.StudentId == studentId &&
                consultation.LecturerId == lecturerId &&
                consultation.ConsultationDate == consultationDate);
    }
}