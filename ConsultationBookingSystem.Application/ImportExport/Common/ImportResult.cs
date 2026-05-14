namespace ConsultationBookingSystem.Application.ImportExport.Common;

public record ImportResult(
    int ImportedCount,
    int SkippedCount,
    string Message);