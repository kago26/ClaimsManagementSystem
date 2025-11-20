using ClaimsManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ClaimsManagementSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<ClaimRequest> Claims { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ClaimRequest>()
                .Property(c => c.HoursWorked)
                .HasPrecision(18, 2);

            modelBuilder.Entity<ClaimRequest>()
                .Property(c => c.HourlyRate)
                .HasPrecision(18, 2);
        }
    }
}