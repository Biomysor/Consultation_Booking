using ConsultationBookingSystem.Domain.Common;

namespace ConsultationBookingSystem.Domain.ConsultationBooking.ValueObjects;

public sealed class ConsultationDuration : ValueObject
{
    public int Minutes { get; private set; }

    private ConsultationDuration()
    {
    }

    private ConsultationDuration(int minutes)
    {
        Minutes = minutes;
    }

    public static ConsultationDuration Create(int minutes)
    {
        if (minutes <= 0)
        {
            throw new InvalidOperationException("Duration must be greater than zero.");
        }

        if (minutes > 120)
        {
            throw new InvalidOperationException("Duration cannot be greater than 120 minutes.");
        }

        return new ConsultationDuration(minutes);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Minutes;
    }
}