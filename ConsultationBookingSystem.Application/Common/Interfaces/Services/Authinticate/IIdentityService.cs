namespace ConsultationBookingSystem.Application.Interfaces.Authinticate;

public interface IIdentityService
{
    Task<IdentityRegisterResult> RegisterAsync(
        string email,
        string password,
        string fullName);

    Task<IdentityLoginResult> LoginAsync(
        string email,
        string password);

    Task<bool> UserExistsByEmailAsync(string email);
}