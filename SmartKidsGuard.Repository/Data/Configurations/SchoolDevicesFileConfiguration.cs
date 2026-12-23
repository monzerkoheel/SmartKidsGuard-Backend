using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartKidsGuard.Core.Models;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class SchoolDevicesFileConfiguration : IEntityTypeConfiguration<SchoolDevicesFile>
    {
        public void Configure(EntityTypeBuilder<SchoolDevicesFile> builder)
        {
            builder.Property(f => f.FileName)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(f => f.FilePath)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.HasOne(f => f.School)
                   .WithMany()
                   .HasForeignKey(f => f.SchoolId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
