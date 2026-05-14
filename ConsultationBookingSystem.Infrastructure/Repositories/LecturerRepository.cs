using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.Infrastructure.Repositories;

public class LecturerRepository : ILecturerRepository
{
    private readonly AppDbContext _dbContext;

    public LecturerRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Lecturer?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Lecturers.FirstOrDefaultAsync(
            lecturer => lecturer.Id == id);
    }

    public async Task<Lecturer?> GetByUserIdAsync(string userId)
    {
        return await _dbContext.Lecturers.FirstOrDefaultAsync(l => l.UserId == userId);
    }

    public async Task<Lecturer?> GetByEmailAsync(string email)
    {
        return await _dbContext.Lecturers
            .Join(
                _dbContext.Users,
                lecturer => lecturer.UserId,
                user => user.Id,
                (lecturer, user) => new
                {
                    Lecturer = lecturer,
                    UserEmail = user.Email
                })
            .Where(x => x.UserEmail == email)
            .Select(x => x.Lecturer)
            .FirstOrDefaultAsync();
    }

    public async Task AddAsync(Lecturer lecturer)
    {
        await _dbContext.Lecturers.AddAsync(lecturer);
    }
}