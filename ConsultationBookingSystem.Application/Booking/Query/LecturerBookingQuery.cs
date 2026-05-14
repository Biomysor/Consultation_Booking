using ConsultationBookingSystem.Application.Booking.Common;
using MediatR;

namespace ConsultationBookingSystem.Application.Booking.Query;

public record LecturerBookingQuery() :  IRequest<List<LecturerBookingResult>>;