using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using ConsultationBookingSystem.Application.Roles.Common;
using ConsultationBookingSystem.Domain.UserRole;
using MediatR;


namespace ConsultationBookingSystem.Application.Roles.AddRole.Command;

public class AddRoleCommandHandler : IRequestHandler<AddRoleCommand, RoleResult>
{
    private readonly IRoleIdentityService _roleIdentityService;

    public AddRoleCommandHandler(IRoleIdentityService roleIdentityService)
    {
        _roleIdentityService = roleIdentityService;
    }

    public async Task<RoleResult> Handle(
        AddRoleCommand request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName))
        {
            throw new InvalidOperationException("Role name is required.");
        }

        if (!IsValidRole(request.RoleName))
        {
            throw new InvalidOperationException("Invalid role.");
        }

        var roleExists = await _roleIdentityService.RoleExistsAsync(request.RoleName);

        if (roleExists)
        {
            throw new InvalidOperationException("Role already exists.");
        }

        await _roleIdentityService.CreateRoleAsync(request.RoleName);

        return new RoleResult(
            "Role created successfully.",
            string.Empty,
            request.RoleName);
    }

    private static bool IsValidRole(string role)
    {
        return role == UserRole.Student ||
               role == UserRole.Lecturer ||
               role == UserRole.Admin;
    }
}