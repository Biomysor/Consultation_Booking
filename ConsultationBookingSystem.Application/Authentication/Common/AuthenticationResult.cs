namespace ConsultationBookingSystem.Application.Authentication.Common;

public class AuthenticationResult
{
    public string UserId { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public string Token { get; set; } = string.Empty;
}