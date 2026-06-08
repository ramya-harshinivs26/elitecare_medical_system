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
/// Entity configuration for claim status history.
/// </summary>
public class ClaimStatusHistoryConfiguration
    : IEntityTypeConfiguration<ClaimStatusHistory>
{
    public void Configure(
        EntityTypeBuilder<ClaimStatusHistory> builder)
    {
        builder.ToTable("ClaimStatusHistories");

        builder.HasKey(x => x.ClaimStatusHistoryId);

        builder.Property(x => x.ClaimStatusHistoryId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ClaimNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.OldStatus)
            .HasMaxLength(100);

        builder.Property(x => x.NewStatus)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.ChangedBy)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(x => x.Remarks)
            .HasMaxLength(1000);

        builder.Property(x => x.ChangedDate)
            .IsRequired();

        builder.HasIndex(x => x.ClaimNumber);

        builder.HasOne(x => x.Claim)
            .WithMany(x => x.ClaimStatusHistories)
            .HasForeignKey(x => x.ClaimNumber)
            .HasPrincipalKey(x => x.ClaimNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
