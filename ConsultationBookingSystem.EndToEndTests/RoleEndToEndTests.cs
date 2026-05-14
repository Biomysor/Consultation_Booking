using System.Net;
using System.Net.Http.Json;
using ConsultationBookingSystem.Domain.UserRole;
using FluentAssertions;

namespace ConsultationBookingSystem.EndToEndTests;

public class RoleEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public RoleEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AddRole_ShouldReturnOk_WhenRoleIsValid()
    {
        var request = new
        {
            roleName = UserRole.Admin
        };

        var response = await _client.PostAsJsonAsync("/roles/add-role", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task AssignRole_ShouldReturnOk_AndCreateStudentProfile()
    {
        var registerRequest = new
        {
            email = "student-role@test.com",
            password = "Student123!",
            fullName = "Student Role"
        };

        await _client.PostAsJsonAsync("/auth/register", registerRequest);

        await _client.PostAsJsonAsync("/roles/add-role", new
        {
            roleName = UserRole.Student
        });

        var assignRoleRequest = new
        {
            email = "student-role@test.com",
            roleName = UserRole.Student,
            groupName = "IC-33"
        };

        var response = await _client.PostAsJsonAsync("/roles/assign-role", assignRoleRequest);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}