namespace ConsultationBookingSystem.Application.ImportExport.Common;

public class ConsultationCsvRecord
{
    public string StudentEmail { get; set; } = string.Empty;

    public string LecturerEmail { get; set; } = string.Empty;

    public DateOnly ConsultationDate { get; set; }

    public int DurationMinutes { get; set; }

    public string Category { get; set; } = string.Empty;
}