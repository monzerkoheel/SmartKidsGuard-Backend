using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection.Emit;

namespace SmartKidsGuard.Repository.Data.Configurations
{
    public class ChildConfiguration : IEntityTypeConfiguration<Child>
    {
        public void Configure(EntityTypeBuilder<Child> builder)
        {
            builder.Property(c => c.StudentId)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(c => c.FullName)
                   .HasMaxLength(100)
                   .IsRequired();

            builder.Property(c => c.Grade)
                   .HasMaxLength(50)
                   .IsRequired(false);

            builder.Property(c => c.ImageUrl)
                   .HasMaxLength(500);

            builder.Property(c => c.BirthDate)
                   .HasColumnType("date");

            builder.HasMany(c => c.Parents)
                   .WithOne(pc => pc.Child)
                   .HasForeignKey(ep => ep.ChildId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.SafeZones)
                   .WithOne(sz => sz.Child)
                   .HasForeignKey(sz => sz.ChildId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Reports)
                   .WithOne(r => r.Child)
                   .HasForeignKey(r => r.ChildId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Notifications)
                   .WithOne(n => n.Child)
                   .HasForeignKey(n => n.ChildId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(c => c.School)
                   .WithMany(s => s.Students)
                   .HasForeignKey(c => c.SchoolId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(c => c.StudentId)
                   .IsUnique();

        }
    }

}
