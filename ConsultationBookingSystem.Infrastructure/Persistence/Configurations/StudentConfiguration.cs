using ConsultationBookingSystem.Domain.StudentProfile;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultationBookingSystem.Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");

        builder.HasKey(s => s.Id);

        builder.Property(s => s.UserId)
            .IsRequired();

        builder.Property(s => s.GroupName)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(s => s.AbsenceCount)
            .IsRequired();

        builder.Property(s => s.HasPenalty)
            .IsRequired();

        builder.Property(s => s.CreatedAt)
            .IsRequired();

        builder.HasIndex(s => s.UserId)
            .IsUnique();
    }
}