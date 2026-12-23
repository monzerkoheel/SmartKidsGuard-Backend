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
    public class SchoolReadersFileConfiguration : IEntityTypeConfiguration<SchoolReadersFile>
    {
        public void Configure(EntityTypeBuilder<SchoolReadersFile> builder)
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
