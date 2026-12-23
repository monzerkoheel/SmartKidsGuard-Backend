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
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.Property(r => r.Token)
                   .HasMaxLength(500)
                   .IsRequired();

            builder.HasIndex(r => r.Token)
                   .IsUnique();


            builder.Property(r => r.ExpirationDate)
                   .IsRequired();

            builder.Property(r => r.CreatedAt)
                   .IsRequired();

            builder.Property(r => r.IsRevoked)
                   .IsRequired();

            builder.HasOne(rf => rf.Parent)
                   .WithMany(p => p.RefreshTokens)
                   .HasForeignKey(rf => rf.ParentId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
