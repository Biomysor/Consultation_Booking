using System.Net;
using System.Net.Http.Json;
using FluentAssertions;

namespace ConsultationBookingSystem.EndToEndTests;

public class AuthEndToEndTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndToEndTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Register_ShouldReturnOk_WhenRequestIsValid()
    {
        var request = new
        {
            email = "student@test.com",
            password = "Student123!",
            fullName = "Student Test"
        };

        var response = await _client.PostAsJsonAsync("/auth/register", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Register_ShouldReturnBadRequest_WhenEmailAlreadyExists()
    {
        var request = new
        {
            email = "duplicate@test.com",
            password = "Student123!",
            fullName = "Duplicate Test"
        };

        var firstResponse = await _client.PostAsJsonAsync("/auth/register", request);
        var secondResponse = await _client.PostAsJsonAsync("/auth/register", request);

        firstResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        secondResponse.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.InternalServerError);
    }

    [Fact]
    public async Task Login_ShouldReturnOk_WhenCredentialsAreValid()
    {
        var registerRequest = new
        {
            email = "login@test.com",
            password = "Student123!",
            fullName = "Login Test"
        };

        var loginRequest = new
        {
            email = "login@test.com",
            password = "Student123!"
        };

        var registerResponse = await _client.PostAsJsonAsync("/auth/register", registerRequest);
        registerResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var loginResponse = await _client.PostAsJsonAsync("/auth/login", loginRequest);

        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}