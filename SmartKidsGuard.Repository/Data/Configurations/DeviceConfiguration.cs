using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            builder.Property(d => d.SerialNumber)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(d => d.SecurityKey)
                   .HasMaxLength(256)
                   .IsRequired();

            builder.Property(d => d.Status)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(d => d.ManufactureDate)
                   .HasColumnType("date");

            builder.Property(d => d.DeactivateDate)
                   .HasColumnType("date");

            builder.HasOne(d => d.Child)
                   .WithOne(c => c.Device)
                   .HasForeignKey<Device>(d => d.ChildId)
                   .OnDelete(DeleteBehavior.SetNull);

            builder.Property(d => d.DeviceIdentifier)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.HasIndex(d => d.SerialNumber)
                   .IsUnique();

            builder.HasIndex(d => d.DeviceIdentifier)
                   .IsUnique();

            builder.HasIndex(d => d.SecurityKey)
                   .IsUnique();
        }
    }
}
