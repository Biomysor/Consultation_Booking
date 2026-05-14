using ConsultationBookingSystem.Application.ImportExport.Common;

namespace ConsultationBookingSystem.Application.Common.Interfaces.ImportExport;

public interface IConsultationImportExportService
{
    Task<ImportResult> ImportConsultationsAsync(
        Stream fileStream,
        CancellationToken cancellationToken);

    Task<ExportResult> ExportConsultationsAsync(
        CancellationToken cancellationToken);
}