using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Command.MakeBooking;

public record BookingCommand(
    string LecturerEmail,
    DateOnly ConsultationDate,
    int DurationMinutes,
    ConsultationCategory Category) : IRequest<BookingResult>;

