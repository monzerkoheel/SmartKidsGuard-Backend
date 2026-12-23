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
    public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
    {
        public void Configure(EntityTypeBuilder<Notification> builder)
        {
            builder.Property(n => n.Title)
                   .HasMaxLength(200)
                   .IsRequired();

            builder.Property(n => n.Type)
                   .HasConversion<string>()
                   .IsRequired();

            builder.Property(n => n.Details)
                   .HasMaxLength(1000);

            builder.Property(n => n.CreatedAt)
                   .IsRequired();

            builder.HasOne(n => n.Event)
                   .WithMany()
                   .HasForeignKey(n => n.EventId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }

}
