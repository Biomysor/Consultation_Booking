using ConsultationBookingSystem.Domain.ConsultationBooking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultationBookingSystem.Infrastructure.Persistence.Configurations;

public class ConsultationConfiguration : IEntityTypeConfiguration<Consultation>
{
    public void Configure(EntityTypeBuilder<Consultation> builder)
    {
        builder.ToTable("Consultations");

        builder.HasKey(consultation => consultation.Id);

        builder.Property(c => c.ConsultationDate)
            .HasColumnType("date")
            .IsRequired();

        builder.Property(consultation => consultation.DurationMinutes)
            .IsRequired();

        builder.Property(consultation => consultation.Category)
            .IsRequired();

        builder.Property(consultation => consultation.Status)
            .IsRequired();

        builder.Property(consultation => consultation.Priority)
            .IsRequired();

        builder.Property(consultation => consultation.CreatedAt)
            .IsRequired();

        builder.HasOne(consultation => consultation.Student)
            .WithMany(student => student.Bookings)
            .HasForeignKey(consultation => consultation.StudentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(consultation => consultation.Lecturer)
            .WithMany(lecturer => lecturer.Bookings)
            .HasForeignKey(consultation => consultation.LecturerId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasIndex(c => c.StudentId);

        builder.HasIndex(c => c.LecturerId);

        builder.HasIndex(c => c.ConsultationDate);
    }
}