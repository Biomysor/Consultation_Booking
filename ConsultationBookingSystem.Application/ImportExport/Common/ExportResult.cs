namespace ConsultationBookingSystem.Application.ImportExport.Common;

public record ExportResult(
    byte[] FileContent,
    string ContentType,
    string FileName);