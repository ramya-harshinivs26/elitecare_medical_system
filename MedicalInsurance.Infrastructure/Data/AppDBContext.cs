/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Infrastructure.Data
{
    /// <summary>
    /// AppDbContext class that inherits from DbContext and represents the database context for the application,
    /// handling the configuration of the database connection and defining
    /// the DbSet properties for the InsureeEntity and PolicyEntity tables.
    /// </summary>
    public class AppDbContext : DbContext
        {
            public AppDbContext(DbContextOptions<AppDbContext> options)
                : base(options)
            {
            }

            // Tables
            public DbSet<InsureeEntity> Insurees { get; set; }

            public DbSet<PolicyEntity> Policies { get; set; }
            public DbSet<InsureePolicyEntity> InsureePolicies { get; set; }

            //public DbSet<ClaimEntity> Claims { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.SumInsured)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.PremiumAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.DeductibleAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.CoPayPercentage)
                .HasPrecision(5, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.RemainingCoverageAmount)
                .HasPrecision(18, 2);

            //modelBuilder.Entity<ClaimEntity>()
            //    .Property(c => c.ApprovedAmount)
            //    .HasPrecision(18, 2);

            //modelBuilder.Entity<ClaimEntity>()
            //    .Property(c => c.ClaimAmount)
            //    .HasPrecision(18, 2);


            modelBuilder.Entity<PolicyEntity>()
                .Property(p => p.SumInsured)
                .HasPrecision(18, 2);
            modelBuilder.Entity<PolicyEntity>()
       .Property(x => x.SumInsured)
       .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(x => x.PremiumAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(x => x.RemainingCoverageAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PolicyEntity>()
                .Property(x => x.MaxClaimLimit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InsureePolicyEntity>()
                .Property(x => x.SumInsured)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InsureePolicyEntity>()
                .Property(x => x.PremiumAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<InsureePolicyEntity>()
                .Property(x => x.RemainingCoverageAmount)
                .HasPrecision(18, 2);
        }
        
    }
    
}
*/