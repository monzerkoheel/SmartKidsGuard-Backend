using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SmartKidsGuard.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Repository.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options){}
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("dbo");

            base.OnModelCreating(modelBuilder); // ⬅️ لازم الأول

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                entity.SetTableName(entity.GetTableName().ToLower());

                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.Name.ToLower());
                }
            }

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                var properties = entityType.ClrType.GetProperties()
                    .Where(p => p.PropertyType.IsEnum
                        || (Nullable.GetUnderlyingType(p.PropertyType)?.IsEnum ?? false));

                foreach (var property in properties)
                {
                    modelBuilder
                        .Entity(entityType.ClrType)
                        .Property(property.Name)
                        .HasConversion<string>();
                }
            }
        }
        public DbSet<Child> Children { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceLocation> DeviceLocations { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<SafeZone> SafeZones { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<RFIDReader> RFIDReaders { get; set; }
        public DbSet<RFIDEvent> RFIDEvents { get; set; }
        public DbSet<ParentChild> ParentChildren { get; set; }
        public DbSet<ChildEvent> ChildEvents { get; set; }
    }
}
