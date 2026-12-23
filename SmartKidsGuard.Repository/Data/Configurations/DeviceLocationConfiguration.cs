using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class DeviceLocationConfiguration : IEntityTypeConfiguration<DeviceLocation>
    {
        public void Configure(EntityTypeBuilder<DeviceLocation> builder)
        {
            builder.Property(dl => dl.Latitude)
                   .HasPrecision(9, 6)
                   .IsRequired();

            builder.Property(dl => dl.Longitude)
                   .HasPrecision(9, 6)
                   .IsRequired();

            builder.Property(dl => dl.Timestamp)
                   .IsRequired();

            builder.HasOne(dl => dl.Device)
                   .WithMany(d => d.DeviceLocations)
                   .HasForeignKey(dl => dl.DeviceId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
