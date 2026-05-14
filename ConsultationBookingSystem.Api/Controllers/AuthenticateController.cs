using ConsultationBookingSystem.Application.Authentication.Commands.Register;
using ConsultationBookingSystem.Application.Authentication.Queries;
using ConsultationBookingSystem.Contracts.Authintication;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("auth")]
[AllowAnonymous]
public class AuthenticateController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    
    public AuthenticateController(IMapper mapper, ISender sender)
    {
        _mapper = mapper;
        _sender = sender;
    }
    
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody]RegisterRequest request)
    {
        try
        {
           var command = _mapper.Map<RegisterCommand>(request);
           var result = await _sender.Send(command);
           
           return Ok(result);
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
            var query = _mapper.Map<LoginQuery>(request);
            var result = await _sender.Send(query);
            
            return Ok(result);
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