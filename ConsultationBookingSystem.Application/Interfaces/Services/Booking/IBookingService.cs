using ConsultationBookingSystem.Application.Booking;

namespace ConsultationBookingSystem.Application.Interfaces.Booking;

public interface IBookingService
{
    Task<BookingResult> MakeBookingAsync(BookingRequest request);
    Task<MarkAbsentResult> MarkAbsentAsync(MarkAbsentRequest request);
}