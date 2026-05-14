using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Interfaces.Repositories;
using ConsultationBookingSystem.Application.Roles.Common;
using ConsultationBookingSystem.Domain.LecturerProfile;
using ConsultationBookingSystem.Domain.StudentProfile;
using ConsultationBookingSystem.Domain.UserRole;
using MediatR;

namespace ConsultationBookingSystem.Application.Roles.AssignRole.Command;

public class AssignRoleCommandHandler : IRequestHandler<AssignRoleCommand, RoleResult>
{
    private readonly IRoleIdentityService _roleIdentityService;
    private readonly IStudentRepository _studentRepository;
    private readonly ILecturerRepository _lecturerRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AssignRoleCommandHandler(
        IRoleIdentityService roleIdentityService,
        IStudentRepository studentRepository,
        ILecturerRepository lecturerRepository,
        IUnitOfWork unitOfWork)
    {
        _roleIdentityService = roleIdentityService;
        _studentRepository = studentRepository;
        _lecturerRepository = lecturerRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<RoleResult> Handle(
        AssignRoleCommand request,
        CancellationToken cancellationToken)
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

        var user = await _roleIdentityService.GetUserByEmailAsync(request.Email);

        if (user is null)
        {
            throw new InvalidOperationException("User not found.");
        }

        var roleExists = await _roleIdentityService.RoleExistsAsync(request.RoleName);

        if (!roleExists)
        {
            throw new InvalidOperationException("Role does not exist. Create role first.");
        }

        var userRoles = await _roleIdentityService.GetUserRolesAsync(user.UserId);

        if (userRoles.Contains(request.RoleName))
        {
            throw new InvalidOperationException("User already has this role.");
        }

        await _roleIdentityService.AddUserToRoleAsync(user.UserId, request.RoleName);

        if (request.RoleName == UserRole.Student)
        {
            var student = Student.Create(
                user.UserId,
                request.GroupName ?? string.Empty);

            await _studentRepository.AddAsync(student);
        }

        if (request.RoleName == UserRole.Lecturer)
        {
            var lecturer = Lecturer.Create(
                user.UserId,
                request.Department ?? string.Empty);

            await _lecturerRepository.AddAsync(lecturer);
        }

        await _unitOfWork.SaveChangesAsync();

        return new RoleResult(
            "Role assigned successfully.",
            user.Email,
            request.RoleName);
    }

    private static bool IsValidRole(string role)
    {
        return role == UserRole.Student ||
               role == UserRole.Lecturer ||
               role == UserRole.Admin;
    }
}