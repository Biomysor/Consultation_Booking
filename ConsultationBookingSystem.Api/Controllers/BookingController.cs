using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Domain.UserRole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("booking")]
public class BookingController : ControllerBase
{
    private readonly IBookingService _bookingService;
    
    public BookingController(IBookingService bookingService)
    {
        _bookingService = bookingService;
    }

    [Authorize(Roles = UserRole.Student)]
    [HttpPost("make-booking")]
    public async Task<IActionResult> Booking([FromBody] MarkAbsentRequest request)
    {
        var result = await _bookingService.MarkAbsentAsync(request);

        return Ok(result);
    }
}