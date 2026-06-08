using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations
{
    public class ClaimConfiguration
        : IEntityTypeConfiguration<ClaimEntity>
    {
        public void Configure(
            EntityTypeBuilder<ClaimEntity> builder)
        {
            builder.ToTable("Claims");

           builder.HasKey(x => x.ClaimNumber);

            builder.Property(x => x.ClaimNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.HasIndex(x => x.ClaimNumber)
                .IsUnique();

            builder.Property(x => x.PolicyNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.InsureeNumber)
                .HasMaxLength(20)
                .IsRequired();

            builder.Property(x => x.HospitalName)
                .HasMaxLength(200);

            builder.Property(x => x.HospitalRegistrationNumber)
                .HasMaxLength(100);

            builder.Property(x => x.Diagnosis)
                .HasMaxLength(1000);

            builder.Property(x => x.TreatmentDescription)
                .HasMaxLength(2000);

            builder.Property(x => x.ClaimAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.CoverageAvailableAtClaimTime)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.CustomerPolicy)
                .WithMany(x => x.Claims)
                .HasForeignKey(x => x.PolicyNumber)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.Insuree)
                .WithMany(x => x.Claims)
                .HasForeignKey(x => x.InsureeNumber)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}