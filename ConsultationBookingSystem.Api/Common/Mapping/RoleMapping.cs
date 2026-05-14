using ConsultationBookingSystem.Application.Roles.AddRole.Command;
using ConsultationBookingSystem.Application.Roles.AssignRole.Command;
using ConsultationBookingSystem.Application.Roles.Common;
using ConsultationBookingSystem.Contracts.Role;
using Mapster;

namespace ConsultationBookingSystem.Api.Common.Mapping;

public class RoleMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<AddRoleRequest, AddRoleCommand>();
        config.NewConfig<AssignRoleRequest, AssignRoleCommand>();
        config.NewConfig<RoleResult, RoleResult>()
            .Map(dest => dest, src => src.Email);
    }
}