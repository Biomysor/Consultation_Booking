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
        DateOnly consultationDate)
    {
        return await _dbContext.Consultations
            .FirstOrDefaultAsync(consultation =>
                consultation.StudentId == studentId &&
                consultation.LecturerId == lecturerId &&
                consultation.ConsultationDate == consultationDate);
    }

    public async Task<List<Consultation>> GetByLecturerIdOrderedByPriorityAsync(Guid lecturerId)
    {
        return await _dbContext.Consultations
            .Where(c => c.LecturerId == lecturerId)
            .OrderByDescending(c => c.Priority)
            .ThenBy(c => c.CreatedAt)
            .ThenBy(c => c.DurationMinutes)
            .ToListAsync();
    }
}