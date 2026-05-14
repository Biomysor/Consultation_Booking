using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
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
            .AsNoTracking()
            .Where(c => c.StudentId == studentId &&
                        c.LecturerId == lecturerId &&
                        c.ConsultationDate == consultationDate)
            .FirstOrDefaultAsync();
    }

    public async Task<List<Consultation>> ListAsync(
        ISpecification<Consultation> specification)
    {
        var query = SpecificationEvaluator.Default.GetQuery(
            _dbContext.Consultations.AsQueryable(),
            specification);

        return await query.ToListAsync();
    }
}