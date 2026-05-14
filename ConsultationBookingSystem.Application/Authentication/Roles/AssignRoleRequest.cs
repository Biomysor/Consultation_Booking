namespace ConsultationBookingSystem.Application.Authentication.Roles;

public class AssignRoleRequest
{
    public string Email { get; set; } = string.Empty;

    public string RoleName { get; set; } = string.Empty;
    
    public string? GroupName { get; set; }

    public string? Department { get; set; }

}