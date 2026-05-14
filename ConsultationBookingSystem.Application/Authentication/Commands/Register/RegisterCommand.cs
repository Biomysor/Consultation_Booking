using ConsultationBookingSystem.Application.Authentication.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Authentication.Commands.Register;

public record RegisterCommand(
    string Email,
    string Password,
    string FullName) : IRequest<AuthenticationResult>;


