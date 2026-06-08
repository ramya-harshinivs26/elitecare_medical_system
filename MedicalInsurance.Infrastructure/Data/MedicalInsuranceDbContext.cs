using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Configurations;
using MedicalInsurance.Infrastructure.SeedData;
using Microsoft.EntityFrameworkCore;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace MedicalInsurance.Infrastructure.Data
{
    public class MedicalInsuranceDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public MedicalInsuranceDbContext(
         DbContextOptions<MedicalInsuranceDbContext> options)
         : base(options)
        {
        }

        public DbSet<InsureeEntity> Insurees
        {
            get;
            set;
        }

        public DbSet<PolicyCategoryEntity> PolicyCategories { get; set; }

        public DbSet<PolicySubCategoryEntity> PolicySubCategories { get; set; }

        public DbSet<PolicyPlanEntity> PolicyPlans { get; set; }

        public DbSet<PolicyBenefitEntity> PolicyBenefits { get; set; }
        public DbSet<PolicyExclusionEntity> PolicyExclusions { get; set; }

        public DbSet<CustomerPolicyEntity> CustomerPolicies { get; set; }
        public DbSet<ClaimEntity> Claims => Set<ClaimEntity>();

        public DbSet<ClaimDocument> ClaimDocuments
            => Set<ClaimDocument>();
        
        public DbSet<MedicalHistoryEntity> MedicalHistories { get; set; }

        public DbSet<ClaimQueryEntity> ClaimQueries { get; set; }
        public DbSet<ClaimStatusHistory> ClaimStatusHistories { get; set; }
        public DbSet<DocumentVerificationEntity> DocumentVerifications { get; set; }

        public DbSet<ClaimReviewEntity> ClaimReviews { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<HospitalUser> HospitalUsers { get; set; }
        public DbSet<SettlementEntity> Settlements { get; set; }
        public DbSet<UIResource> UIResources { get; set; }

        protected override void OnModelCreating(
            ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hospital>()
                .HasIndex(h => h.HospitalCode)
                .IsUnique();

            modelBuilder.Entity<Hospital>()
                .HasIndex(h => h.Email)
                .IsUnique();

            modelBuilder.Entity<HospitalUser>()
                .HasOne(hu => hu.Hospital)
                .WithMany(h => h.HospitalUsers)
                .HasForeignKey(hu => hu.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ClaimEntity>()
                .HasOne(c => c.Hospital)
                .WithMany(h => h.Claims)
                .HasForeignKey(c => c.HospitalId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SettlementEntity>()
                .HasOne(s => s.Claim)
                .WithOne(c => c.Settlement)
                .HasForeignKey<SettlementEntity>(s => s.ClaimNumber)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(MedicalInsuranceDbContext).Assembly);

            modelBuilder.Entity<PolicyCategoryEntity>()
                .HasData(PolicySeedData.GetPolicyCategories());

            modelBuilder.Entity<PolicySubCategoryEntity>()
                        .HasData(PolicySeedData.GetPolicySubCategories());

            modelBuilder.Entity<PolicyPlanEntity>()
                        .HasData(PolicySeedData.GetPolicyPlans());

            modelBuilder.Entity<PolicyBenefitEntity>()
                        .HasData(PolicySeedData.GetPolicyBenefits());

            modelBuilder.Entity<PolicyExclusionEntity>()
                        .HasData(PolicySeedData.GetPolicyExclusions());

            modelBuilder.ApplyConfiguration(
                    new ClaimConfiguration());

            modelBuilder.ApplyConfiguration(
                new ClaimDocumentConfiguration());

            modelBuilder.Entity<MedicalHistoryEntity>()
                     .HasKey(x => x.MedicalHistoryId);

            modelBuilder.Entity<MedicalHistoryEntity>()
                .Property(x => x.DiseaseName)
                .HasMaxLength(100);

            modelBuilder.Entity<MedicalHistoryEntity>()
                .HasOne(x => x.Insuree)
                .WithMany()
                .HasForeignKey(x => x.InsureeNumber)
                .HasPrincipalKey(x => x.InsureeNumber);

        }
    }
}