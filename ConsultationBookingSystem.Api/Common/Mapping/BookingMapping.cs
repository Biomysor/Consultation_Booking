using ConsultationBookingSystem.Application.Booking.Command;
using ConsultationBookingSystem.Application.Booking.Command.MakeBooking;
using ConsultationBookingSystem.Application.Booking.Command.MarkAbsent;
using ConsultationBookingSystem.Application.Booking.Common;
using ConsultationBookingSystem.Contracts.Booking;
using ConsultationBookingSystem.Contracts.Booking.LecturerBooking;
using ConsultationBookingSystem.Contracts.Booking.MakeBooking;
using ConsultationBookingSystem.Contracts.Booking.MarkAbsent;
using Mapster;

namespace ConsultationBookingSystem.Api.Common.Mapping;

public class BookingMapping : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<BookingRequest, BookingCommand>();
        config.NewConfig<MarkAbsentRequest, MarkAbsentCommand>();
        
        config.NewConfig<BookingResult, BookingResponce>()
            .Map(dest => dest, src => src.Id);
        
        config.NewConfig<MarkAbsentResult, MarkAbsentCommand>()
            .Map(dest => dest, src => src.Email);
        
        config.NewConfig<LecturerBookingResult, LecturerBookingResponse>()
            .Map(dest => dest, src => src.Id);
        
    }
}