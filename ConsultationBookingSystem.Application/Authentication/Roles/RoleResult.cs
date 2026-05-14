namespace ConsultationBookingSystem.Application.Authentication.Roles;

public class RoleResult
{
    public string Message { get; set; } = string.Empty;

    public string? Email { get; set; }

    public string? Role { get; set; }
}