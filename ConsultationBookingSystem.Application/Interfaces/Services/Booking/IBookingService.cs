using ConsultationBookingSystem.Application.Booking;
using ConsultationBookingSystem.Domain.LecturerProfile;

namespace ConsultationBookingSystem.Application.Interfaces.Booking;

public interface IBookingService
{
    Task<BookingResult> MakeBookingAsync(BookingRequest request);
    Task<MarkAbsentResult> MarkAbsentAsync(MarkAbsentRequest request);
    Task<List<LecturerBookingResponse>> GetAllLecturersAsync();
}