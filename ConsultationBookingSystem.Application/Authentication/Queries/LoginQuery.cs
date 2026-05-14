using ConsultationBookingSystem.Application.Authentication.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Authentication.Queries;

public record LoginQuery(
    string Email,
    string Password) : IRequest<AuthenticationResult>;
    