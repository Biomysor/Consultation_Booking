using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Application.Booking.Command.MakeBooking;
using ConsultationBookingSystem.Application.Booking.Command.MarkAbsent;
using ConsultationBookingSystem.Application.Booking.Query;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Contracts.Booking;
using ConsultationBookingSystem.Contracts.Booking.MakeBooking;
using ConsultationBookingSystem.Contracts.Booking.MarkAbsent;
using ConsultationBookingSystem.Domain.UserRole;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("booking")]
public class BookingController : ControllerBase
{
    private readonly IMapper _mapper;
    private readonly ISender _sender;

    public BookingController(IMapper mapper, ISender sender)
    {
        _mapper = mapper;
        _sender = sender;
    }

    [Authorize(Roles = UserRole.Student)]
    [HttpPost("make-booking")]
    public async Task<IActionResult> Booking([FromBody] BookingRequest request)
    {
        try
        {
            var command = _mapper.Map<BookingCommand>(request);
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

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpPost("mark-absent")]
    public async Task<IActionResult> MarkAbsent([FromBody] MarkAbsentRequest request)
    {
        try
        {
            var command = _mapper.Map<MarkAbsentCommand>(request);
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

    [Authorize(Roles = UserRole.Lecturer)]
    [HttpGet("bookings")]
    public async Task<IActionResult> GetBookings()
    {
        try
        {
            var query = new LecturerBookingQuery();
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