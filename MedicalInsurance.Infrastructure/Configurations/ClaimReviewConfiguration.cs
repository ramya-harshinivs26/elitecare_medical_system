using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Claim Review.
/// </summary>
public class ClaimReviewConfiguration
    : IEntityTypeConfiguration<ClaimReviewEntity>
{
    public void Configure(
        EntityTypeBuilder<ClaimReviewEntity> builder)
    {
        builder.ToTable("ClaimReviews");

        builder.HasKey(x => x.ClaimReviewId);

        builder.Property(x => x.ClaimReviewId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ClaimNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.ReviewerUserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ReviewRemarks)
            .HasMaxLength(1000);

        builder.Property(x => x.ApprovedAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(x => x.Decision)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.ReviewStatus)
            .HasConversion<string>()
            .HasMaxLength(100);

        builder.Property(x => x.CreatedDate)
            .IsRequired();

        builder.Property(x => x.UpdatedDate);

        builder.HasIndex(x => x.ClaimNumber)
            .IsUnique();

        builder.HasOne(x => x.Claim)
            .WithMany(x => x.ClaimReviews)
            .HasForeignKey(x => x.ClaimNumber)
            .HasPrincipalKey(x => x.ClaimNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
