using ConsultationBookingSystem.Application.Common.Interfaces.ImportExport;
using ConsultationBookingSystem.Domain.UserRole;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ConsultationBookingSystem.Api.Controllers;

[ApiController]
[Route("import-export")]
public class ImportExportController : ControllerBase
{
    private readonly IConsultationImportExportService _importExportService;

    public ImportExportController(
        IConsultationImportExportService importExportService)
    {
        _importExportService = importExportService;
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpPost("consultations/import")]
    [RequestSizeLimit(10_000_000)]
    public async Task<IActionResult> ImportConsultations(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file.Length == 0)
        {
            return BadRequest(new
            {
                message = "File is empty."
            });
        }

        await using var stream = file.OpenReadStream();

        var result = await _importExportService.ImportConsultationsAsync(
            stream,
            cancellationToken);

        return Ok(result);
    }

    [Authorize(Roles = UserRole.Admin)]
    [HttpGet("consultations/export")]
    public async Task<IActionResult> ExportConsultations(
        CancellationToken cancellationToken)
    {
        var result = await _importExportService.ExportConsultationsAsync(
            cancellationToken);

        return File(
            result.FileContent,
            result.ContentType,
            result.FileName);
    }
}