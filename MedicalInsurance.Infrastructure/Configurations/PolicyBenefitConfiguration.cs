using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations
{
    public class PolicyBenefitConfiguration : IEntityTypeConfiguration<PolicyBenefitEntity>
    {
        public void Configure(EntityTypeBuilder<PolicyBenefitEntity> builder)
        {
            builder.HasKey(x => x.PolicyBenefitId);

            builder.Property(x => x.BenefitName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasOne(b => b.PolicyPlan)
                .WithMany(p => p.Benefits)
                .HasForeignKey(b => b.PolicyPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
