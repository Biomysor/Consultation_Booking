using ConsultationBookingSystem.Application.Authentication.Roles;

namespace ConsultationBookingSystem.Application.Interfaces.Authinticate;

public interface IRoleService
{
    Task<RoleResult> AddRoleAsync(AddRoleRequest request);
    Task<RoleResult> AssignRoleAsync(AssignRoleRequest request);
}