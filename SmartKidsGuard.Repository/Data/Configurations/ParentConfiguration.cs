using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class ParentConfiguration : IEntityTypeConfiguration<Parent>
    {
        public void Configure(EntityTypeBuilder<Parent> builder)
        {
            builder.Property(p => p.Address)
                   .HasMaxLength(250);

            builder.Property(p => p.Relation)
                   .HasMaxLength(100);

            builder.Property(p => p.ImageUrl)
                   .HasMaxLength(500);

            builder.Property(p => p.IsNotificationsEnabled)
                   .IsRequired();

            builder.Property(p => p.IsReportsEnabled)
                   .IsRequired();

            builder.HasMany(p => p.Children)
                   .WithOne(pc => pc.Parent)
                   .HasForeignKey(ep => ep.ParentId)
                   .OnDelete(DeleteBehavior.Cascade);

            
        }
    }
}
