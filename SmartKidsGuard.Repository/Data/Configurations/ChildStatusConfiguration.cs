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
    public class ChildStatusConfiguration : IEntityTypeConfiguration<ChildStatus>
    {
        public void Configure(EntityTypeBuilder<ChildStatus> builder)
        {
            builder.HasKey(cs => cs.Id);

            builder.Property(cs => cs.ChildId)
                .IsRequired();

            builder.HasIndex(cs => cs.ChildId)
                .IsUnique();

            builder.HasOne(cs => cs.Child)
                .WithOne(c => c.ChildStatus)
                .HasForeignKey<ChildStatus>(cs => cs.ChildId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(cs => cs.LocationState)
                .HasConversion<string>();

            builder.Property(cs => cs.SignalState)
                .HasConversion<string>();

            builder.Property(cs => cs.BraceletState)
                .HasConversion<string>();

            builder.Property(cs => cs.BatteryState)
                .HasConversion<string>();

            builder.Property(cs => cs.RFIDState)
                .HasConversion<string>();

            builder.Property(cs => cs.AIState)
                .HasConversion<string>();
        }
    }
}
