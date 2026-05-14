using ConsultationBookingSystem.Domain.ConsultationBooking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ConsultationBookingSystem.Infrastructure.Persistence.Configurations;

public class ConsultationSlotConfiguration : IEntityTypeConfiguration<ConsultationSlot>
{
    public void Configure(EntityTypeBuilder<ConsultationSlot> builder)
    {
        builder.ToTable("ConsultationSlots");

        builder.HasKey(slot => slot.Id);

        builder.Property(slot => slot.StartTime)
            .IsRequired();

        builder.Property(slot => slot.EndTime)
            .IsRequired();

        builder.Property(slot => slot.IsAvailable)
            .IsRequired();

        builder.HasOne(slot => slot.Lecturer)
            .WithMany(lecturer => lecturer.Slots)
            .HasForeignKey(slot => slot.LecturerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasIndex(slot => slot.LecturerId);
        builder.HasIndex(slot => slot.StartTime);
    }
}