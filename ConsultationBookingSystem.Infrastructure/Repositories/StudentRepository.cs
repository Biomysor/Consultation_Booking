using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ConsultationBookingSystem.Infrastructure.Repositories;

public class StudentRepository : IStudentRepository
{
    private readonly AppDbContext _dbContext;

    public StudentRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Student?> GetByIdAsync(Guid id)
    {
        return await _dbContext.Students.FirstOrDefaultAsync(
            student => student.Id == id);
    }

    public async Task<Student?> GetByEmailAsync(string email)
    {
        return await _dbContext.Students
            .Join(
                _dbContext.Users,
                student => student.UserId,
                user => user.Id,
                (student, user) => new
                {
                    Student = student,
                    UserEmail = user.Email
                })
            .Where(x => x.UserEmail == email)
            .Select(x => x.Student)
            .FirstOrDefaultAsync();
    }

    public async Task<Student?> GetByUserIdAsync(string userId)
    {
        return await _dbContext.Students.FirstOrDefaultAsync(s => s.UserId == userId);
    }

    public async Task AddAsync(Student student)
    {
        await _dbContext.Students.AddAsync(student); 
    }
}