using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class RFIDReaderConfiguration : IEntityTypeConfiguration<RFIDReader>
    {
        public void Configure(EntityTypeBuilder<RFIDReader> builder)
        {
            builder.Property(r => r.SerialNumber)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(r => r.ReaderIdentifier)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(r => r.SerialNumber)
                   .IsUnique();

            builder.HasIndex(r => r.ReaderIdentifier)
                   .IsUnique();

            builder.HasOne(r => r.School)
                   .WithMany()
                   .HasForeignKey(r => r.SchoolId)
                   .OnDelete(DeleteBehavior.SetNull);
        }
    }
}