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
    public class PolicySubCategoryConfiguration :
        IEntityTypeConfiguration<PolicySubCategoryEntity>
    {
        public void Configure(
            EntityTypeBuilder<PolicySubCategoryEntity> builder)
        {
            builder.ToTable("PolicySubCategories");

            builder.HasKey(x => x.PolicySubCategoryId);

            builder.Property(x => x.PolicySubCategoryId)
                .HasMaxLength(25);

            builder.Property(x => x.SubCategoryName)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasOne(x => x.PolicyCategory)
                .WithMany(x => x.PolicySubCategories)
                .HasForeignKey(x => x.PolicyCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
