using ConsultationBookingSystem.Application.Authentication.Roles;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Domain.UserRole;
using ConsultationBookingSystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ConsultationBookingSystem.Infrastructure.Services.Authintication;

public class RoleService : IRoleService
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    public RoleService(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager, ILecturerRepository lecturerRepository, IStudentRepository studentRepository, IUnitOfWork unitOfWork)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _lecturerRepository = lecturerRepository;
        _studentRepository = studentRepository;
        _unitOfWork = unitOfWork;
    }
    
    public async Task<RoleResult> AddRoleAsync(AddRoleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new InvalidOperationException("Role name is required.");
        }

        if (!IsValidRole(request.RoleName))
        {
            throw new InvalidOperationException("Invalid role.");
        }

        var roleExists = await _roleManager.RoleExistsAsync(request.RoleName);

        if (roleExists)
        {
            throw new InvalidOperationException("Role already exists.");
        }

        var result = await _roleManager.CreateAsync(new IdentityRole(request.RoleName));

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException(errors);
        }

        return new RoleResult
        {
            Message = "Role created successfully.",
            Role = request.RoleName
        };
    }

    public async Task<RoleResult> AssignRoleAsync(AssignRoleRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new InvalidOperationException("Email is required.");
        }

        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new InvalidOperationException("Role name is required.");
        }

        if (!IsValidRole(request.RoleName))
        {
            throw new InvalidOperationException("Invalid role.");
        }

        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        var roleExists = await _roleManager.RoleExistsAsync(request.RoleName);

        if (!roleExists)
        {
            throw new InvalidOperationException("Role does not exist. Create role first.");
        }

        var userRoles = await _userManager.GetRolesAsync(user);

        if (userRoles.Contains(request.RoleName))
        {
            throw new InvalidOperationException("User already has this role.");
        }

        var result = await _userManager.AddToRoleAsync(user, request.RoleName);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new InvalidOperationException(errors);
        }
        
        if (request.RoleName == UserRole.Student)
        {
            var student = new Student
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                GroupName = request.GroupName ?? string.Empty,
                AbsenceCount = 0,
                HasPenalty = false,
                CreatedAt = DateTime.UtcNow
            };

            await _studentRepository.AddAsync(student);
        }

        if (request.RoleName == UserRole.Lecturer)
        {
            var lecturer = new Lecturer
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Department = request.Department ?? string.Empty,
                CreatedAt = DateTime.UtcNow
            };

            await _lecturerRepository.AddAsync(lecturer);
        }

        await _unitOfWork.SaveChangesAsync();

        return new RoleResult
        {
            Message = "Role assigned successfully.",
            Email = user.Email,
            Role = request.RoleName
        };
    }

    private static bool IsValidRole(string role)
    {
        return role == UserRole.Student ||
               role == UserRole.Lecturer ||
               role == UserRole.Admin;
    }
}