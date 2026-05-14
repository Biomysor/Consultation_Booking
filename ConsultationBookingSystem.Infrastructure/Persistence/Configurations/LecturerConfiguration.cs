using ConsultationBookingSystem.Domain.LecturerProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultationBookingSystem.Infrastructure.Persistence.Configurations;


public class LecturerConfiguration : IEntityTypeConfiguration<Lecturer>
{
    public void Configure(EntityTypeBuilder<Lecturer> builder)
    {
        builder.ToTable("Lecturers");

        builder.HasKey(l => l.Id);

        builder.Property(l => l.UserId)
            .IsRequired();

        builder.Property(l => l.Department)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(l => l.CreatedAt)
            .IsRequired();

        builder.HasIndex(l => l.UserId)
            .IsUnique();
    }
}