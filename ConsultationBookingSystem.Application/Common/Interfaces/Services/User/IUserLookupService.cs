using ConsultationBookingSystem.Application.Authentication.User;

namespace ConsultationBookingSystem.Application.Interfaces.Services.User;

public interface IUserLookupService
{
    Task<UserLookupResult?> GetByEmailAsync(string email);
    Task<UserLookupResult?> GetByUserIdAsync(string userId);
}