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
    public class ParentChildConfiguration : IEntityTypeConfiguration<ParentChild>
    {
        public void Configure(EntityTypeBuilder<ParentChild> builder)
        {
            builder.HasIndex(pc => new { pc.ParentId, pc.ChildId })
                   .IsUnique();

        }

    }
}
