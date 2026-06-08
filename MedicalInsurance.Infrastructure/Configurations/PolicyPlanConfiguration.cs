using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Infrastructure.Configurations
{
    public class PolicyPlanConfiguration :
        IEntityTypeConfiguration<PolicyPlanEntity>
    {
        public void Configure(
            EntityTypeBuilder<PolicyPlanEntity> builder)
        {
            builder.ToTable("PolicyPlans");

            builder.HasKey(x => x.PolicyPlanId);

            builder.Property(x => x.PolicyPlanId)
                .HasMaxLength(50);

            builder.Property(x => x.PlanName)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(x => x.PlanCode)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(x => x.Description)
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(x => x.CoverageAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.PremiumAmount)
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.RoomRentLimitPerDay)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.PolicyCategory)
                .WithMany(x => x.PolicyPlans)
                .HasForeignKey(x => x.PolicyCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PolicySubCategory)
                .WithMany(x => x.PolicyPlans)
                .HasForeignKey(x => x.PolicySubCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}