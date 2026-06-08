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
    public class PolicyCategoryConfiguration :
        IEntityTypeConfiguration<PolicyCategoryEntity>
    {
        public void Configure(
            EntityTypeBuilder<PolicyCategoryEntity> builder)
        {
            builder.ToTable("PolicyCategories");

            builder.HasKey(x => x.PolicyCategoryId);

            builder.Property(x => x.PolicyCategoryId)
                .HasMaxLength(20);

            builder.Property(x => x.CategoryName)
                .HasMaxLength(100)
                .IsRequired();

            builder.HasIndex(x => x.CategoryName)
                .IsUnique();
        }
    }
}
