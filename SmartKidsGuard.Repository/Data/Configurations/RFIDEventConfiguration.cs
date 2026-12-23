using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class RFIDEventConfiguration : IEntityTypeConfiguration<RFIDEvent>
    {
        public void Configure(EntityTypeBuilder<RFIDEvent> builder)
        {
            builder.Property(e => e.Timestamp)
                   .IsRequired();

            builder.HasOne(e => e.RFIDReader)
                   .WithMany(r => r.RFIDEvents)
                   .HasForeignKey(e => e.ReaderId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(e => e.Device)
                   .WithMany()
                   .HasForeignKey(e => e.DeviceId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(e => new { e.DeviceId, e.Timestamp });

            builder.HasIndex(e => e.ReaderId);
        }
    }
}