using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class SchoolConfiguration : IEntityTypeConfiguration<School>
    {
        public void Configure(EntityTypeBuilder<School> builder)
        {
            builder.Property(s => s.Name)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(s => s.Code)
                   .HasMaxLength(10)
                   .IsRequired();

            builder.Property(s => s.Address)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.Property(s => s.SupportEmail)
                   .HasMaxLength(256);

            builder.Property(s => s.SchoolAdministrationPhoneNumber)
                   .HasMaxLength(11)
                   .IsRequired(true);

            builder.Property(s => s.SupervisorBusPhoneNumber)
                   .HasMaxLength(11)
                   .IsRequired(true);

            builder.Property(s => s.SchoolSecurityPhoneNumber)
                   .HasMaxLength(11)
                   .IsRequired(true);

            builder.HasIndex(s => s.Name)
                   .IsUnique();

            builder.HasIndex(s => s.Code)
                   .IsUnique();

            builder.Property(s => s.Code)
               .HasConversion(
                    v => v.ToUpper(),   
                    v => v             
               );

            builder.HasMany(s => s.Students)
                   .WithOne(c => c.School)
                   .HasForeignKey(c => c.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.RFIDReaders)
                   .WithOne(r => r.School)
                   .HasForeignKey(r => r.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(s => s.Devices)
                   .WithOne(d => d.School)
                   .HasForeignKey(d => d.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}