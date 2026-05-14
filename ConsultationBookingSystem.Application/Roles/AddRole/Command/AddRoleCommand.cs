using ConsultationBookingSystem.Application.Roles.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Roles.AddRole.Command;

public record AddRoleCommand(string RoleName) : IRequest<RoleResult>;