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
    public class ChildEventConfiguration : IEntityTypeConfiguration<ChildEvent>
    {
        public void Configure(EntityTypeBuilder<ChildEvent> builder)
        {
            builder.Property(e => e.EventType)
                   .HasMaxLength(50)
                   .HasConversion<string>();


            builder.HasOne(e => e.Child)
                   .WithMany()
                   .HasForeignKey(e => e.ChildId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(e => e.SafeZone)
                   .WithMany()
                   .HasForeignKey(e => e.SafeZoneId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
