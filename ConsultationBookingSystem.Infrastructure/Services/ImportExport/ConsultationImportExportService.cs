using System.Globalization;
using ConsultationBookingSystem.Application.Common.Interfaces.ImportExport;
using ConsultationBookingSystem.Application.ImportExport.Common;
using ConsultationBookingSystem.Application.Interfaces.Booking;
using ConsultationBookingSystem.Domain.ConsultationBooking;
using ConsultationBookingSystem.Infrastructure.Persistence;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using EFCore.BulkExtensions;

namespace ConsultationBookingSystem.Infrastructure.Services.ImportExport;

public class ConsultationImportExportService : IConsultationImportExportService
{
    private readonly AppDbContext _dbContext;
    private readonly ICountPriorityService _countPriorityService;

    public ConsultationImportExportService(
        AppDbContext dbContext,
        ICountPriorityService countPriorityService)
    {
        _dbContext = dbContext;
        _countPriorityService = countPriorityService;
    }

    public async Task<ImportResult> ImportConsultationsAsync(
        Stream fileStream,
        CancellationToken cancellationToken)
    {
        using var reader = new StreamReader(fileStream);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var records = csv.GetRecords<ConsultationCsvRecord>().ToList();

        if (records.Count == 0)
        {
            return new ImportResult(
                0,
                0,
                "CSV file is empty.");
        }

        var studentEmails = records
            .Select(r => r.StudentEmail.Trim())
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct()
            .ToList();

        var lecturerEmails = records
            .Select(r => r.LecturerEmail.Trim())
            .Where(e => !string.IsNullOrWhiteSpace(e))
            .Distinct()
            .ToList();

        var students = await _dbContext.Students
            .Join(
                _dbContext.Users,
                student => student.UserId,
                user => user.Id,
                (student, user) => new
                {
                    Student = student,
                    Email = user.Email ?? string.Empty
                })
            .Where(x => studentEmails.Contains(x.Email))
            .ToListAsync(cancellationToken);

        var lecturers = await _dbContext.Lecturers
            .Join(
                _dbContext.Users,
                lecturer => lecturer.UserId,
                user => user.Id,
                (lecturer, user) => new
                {
                    Lecturer = lecturer,
                    Email = user.Email ?? string.Empty
                })
            .Where(x => lecturerEmails.Contains(x.Email))
            .ToListAsync(cancellationToken);

        var consultations = new List<Consultation>(records.Count);
        var skippedCount = 0;

        foreach (var record in records)
        {
            var studentEmail = record.StudentEmail.Trim();
            var lecturerEmail = record.LecturerEmail.Trim();

            var student = students
                .FirstOrDefault(x => x.Email == studentEmail)
                ?.Student;

            if (student is null)
            {
                skippedCount++;
                continue;
            }

            var lecturer = lecturers
                .FirstOrDefault(x => x.Email == lecturerEmail)
                ?.Lecturer;

            if (lecturer is null)
            {
                skippedCount++;
                continue;
            }

            if (!Enum.TryParse<ConsultationCategory>(
                    record.Category,
                    true,
                    out var category))
            {
                skippedCount++;
                continue;
            }

            var priority = _countPriorityService.CountPriority(
                category,
                record.DurationMinutes,
                student.HasPenalty);

            var consultation = Consultation.Create(
                student.Id,
                lecturer.Id,
                record.ConsultationDate,
                record.DurationMinutes,
                category,
                priority);

            consultations.Add(consultation);
        }

        if (consultations.Count == 0)
        {
            return new ImportResult(
                0,
                skippedCount,
                "No valid consultations were imported.");
        }

        await _dbContext.BulkInsertAsync(
            consultations,
            cancellationToken: cancellationToken);

        return new ImportResult(
            consultations.Count,
            skippedCount,
            "Consultations imported successfully.");
    }

    public async Task<ExportResult> ExportConsultationsAsync(
        CancellationToken cancellationToken)
    {
        var consultations = await _dbContext.Consultations
            .AsNoTracking()
            .Select(c => new
            {
                c.Id,
                c.StudentId,
                c.LecturerId,
                c.ConsultationDate,
                c.DurationMinutes,
                Category = c.Category.ToString(),
                Status = c.Status.ToString(),
                c.Priority
            })
            .ToListAsync(cancellationToken);

        await using var memoryStream = new MemoryStream();
        await using var writer = new StreamWriter(memoryStream, leaveOpen: true);
        await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        csv.WriteRecords(consultations);

        await writer.FlushAsync(cancellationToken);

        return new ExportResult(
            memoryStream.ToArray(),
            "text/csv",
            $"consultations-{DateTime.UtcNow:yyyyMMddHHmmss}.csv");
    }
}