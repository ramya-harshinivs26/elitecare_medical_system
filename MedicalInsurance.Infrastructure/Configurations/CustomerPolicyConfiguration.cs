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
    public class CustomerPolicyConfiguration :
        IEntityTypeConfiguration<CustomerPolicyEntity>
    {
        public void Configure(
            EntityTypeBuilder<CustomerPolicyEntity> builder)
        {
            builder.ToTable("CustomerPolicies");

            builder.HasKey(x => x.PolicyNumber);

            builder.Property(x => x.PolicyNumber)
                .HasMaxLength(50);

            builder.Property(x => x.InsureeNumber)
                .HasMaxLength(20);

            builder.Property(x => x.PolicyPlanId)
                .HasMaxLength(50);

            builder.Property(x => x.PremiumAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.PremiumStatus)
                .IsRequired();

            builder.Property(x => x.CoverageAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(x => x.RemainingCoverageAmount)
                .HasColumnType("decimal(18,2)");

            builder.HasOne(x => x.Insuree)
                .WithMany(x => x.Policies)
                .HasForeignKey(x => x.InsureeNumber)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(x => x.PolicyPlan)
                .WithMany(x => x.CustomerPolicies)
                .HasForeignKey(x => x.PolicyPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
