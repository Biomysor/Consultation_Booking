using ConsultationBookingSystem.Application.Roles.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Roles.AssignRole.Command;

public record AssignRoleCommand(
    string Email,
    string RoleName,
    string? GroupName,
    string? Department) : IRequest<RoleResult>;

