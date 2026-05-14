using System.Diagnostics.CodeAnalysis;
using ConsultationBookingSystem.Domain.UserRole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[ExcludeFromCodeCoverage]
public class TestController : ControllerBase
{
    [Authorize(Roles = UserRole.Student)]
    [HttpGet("student")]
    public IActionResult StudentOnly()
    {
        return Ok("Only student can see this.");
    }

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpGet("lecturer")]
    public IActionResult LecturerOnly()
    {
        return Ok("Only lecturer can see this.");
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpGet("admin")]
    public IActionResult AdminOnly()
    {
        return Ok("Only admin can see this.");
    }
}