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
    public class SafeZoneConfiguration : IEntityTypeConfiguration<SafeZone>
    {
        public void Configure(EntityTypeBuilder<SafeZone> builder)
        {
            builder.Property(sz => sz.Name)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(sz => sz.CenterLatitude)
                   .HasPrecision(9, 6)
                   .IsRequired();

            builder.Property(sz => sz.CenterLongitude)
                   .HasPrecision(9, 6)
                   .IsRequired();

            builder.Property(sz => sz.Radius)
                   .IsRequired();
        }
    }

}
