namespace ConsultationBookingSystem.Application.Interfaces.Authinticate;

public interface IRoleIdentityService
{
    Task<bool> RoleExistsAsync(string roleName);

    Task CreateRoleAsync(string roleName);
    
    Task<IdentityUserResult?> GetUserByEmailAsync(string email);

    Task<IReadOnlyList<string>> GetUserRolesAsync(string userId);

    Task AddUserToRoleAsync(string userId, string roleName);
}