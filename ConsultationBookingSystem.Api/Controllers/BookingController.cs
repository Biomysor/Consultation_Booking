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
    public async Task<IActionResult> Booking([FromBody] BookingRequest request)
    {
        try
        {
            var result = await _bookingService.MakeBookingAsync(request);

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
    
    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost("mark-absent")]
    public async Task<IActionResult> MarkAbsent([FromBody] MarkAbsentRequest request)
    {
        try
        {       
            var result = await _bookingService.MarkAbsentAsync(request);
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

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpGet("bookings")]
    public async Task<IActionResult> GetBookings()
    {
        try
        {
            var result = await _bookingService.GetAllLecturersAsync();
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