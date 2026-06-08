using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations
{
    public class PolicyExclusionConfiguration : IEntityTypeConfiguration<PolicyExclusionEntity>
    {
        public void Configure(EntityTypeBuilder<PolicyExclusionEntity> builder)
        {
            builder.HasKey(x => x.PolicyExclusionId);

            builder.Property(x => x.ExclusionName)
                .IsRequired()
                .HasMaxLength(150);

            builder.Property(x => x.Description)
                .HasMaxLength(500);

            builder.HasOne(e => e.PolicyPlan)
                .WithMany(p => p.Exclusions)
                .HasForeignKey(e => e.PolicyPlanId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
