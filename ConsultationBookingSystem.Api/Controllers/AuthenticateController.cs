using ConsultationBookingSystem.Application.Authentication.Login;
using ConsultationBookingSystem.Application.Authentication.Register;
using ConsultationBookingSystem.Application.Interfaces.Authinticate;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("auth")]
[AllowAnonymous]
public class AuthenticateController : ControllerBase
{
    private readonly IAuthService _authService;
    
    public AuthenticateController(IAuthService authService)
    {
        _authService = authService;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody]RegisterRequest request)
    {
        try
        {
            var response = await _authService.Register(request);
            return Ok(response);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody]LoginRequest request)
    {
        try
        {
            var responce = await _authService.Login(request);
            return Ok(responce);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
  
    }
}