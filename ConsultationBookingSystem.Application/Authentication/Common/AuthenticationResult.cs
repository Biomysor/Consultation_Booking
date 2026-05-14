namespace ConsultationBookingSystem.Application.Authentication.Common;

public record AuthenticationResult(
    string UserId,
    string Email,
    string Role,
    string Token);
