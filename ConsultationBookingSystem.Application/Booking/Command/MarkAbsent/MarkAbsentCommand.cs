using ConsultationBookingSystem.Application.Booking.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Command.MarkAbsent;

public record MarkAbsentCommand(
    string StudentEmail,
    DateOnly ConsultationDate) : IRequest<MarkAbsentResult>;