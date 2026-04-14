using Microsoft.EntityFrameworkCore;
using System;
using ProviderOptimizer.Domain.Entities;
using System.Collections.Generic;
using System.Text;

namespace ProviderOptimizer.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public DbSet<Provider> Providers { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Provider>(entity =>
            {
                entity.HasKey(p => p.Id);

                entity.OwnsOne(p => p.Location, location =>
                {
                    location.Property(l => l.Latitude).HasColumnName("Latitude");
                    location.Property(l => l.Longitude).HasColumnName("Longitude");
                });
            });
        }
    }
}