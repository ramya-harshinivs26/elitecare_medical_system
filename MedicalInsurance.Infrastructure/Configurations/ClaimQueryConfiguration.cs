using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for Claim Query.
/// </summary>
public class ClaimQueryConfiguration
    : IEntityTypeConfiguration<ClaimQueryEntity>
{
    public void Configure(
        EntityTypeBuilder<ClaimQueryEntity> builder)
    {
        builder.ToTable("ClaimQueries");

        builder.HasKey(x => x.ClaimQueryId);

        builder.Property(x => x.ClaimQueryId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.ClaimNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.QueryText)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(x => x.ResponseText)
            .HasMaxLength(2000);

        builder.Property(x => x.Status)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(x => x.QueryRaisedDate)
            .IsRequired();

        builder.Property(x => x.CreatedDate)
            .IsRequired();

        builder.HasIndex(x => x.ClaimNumber);

        builder.HasOne(x => x.Claim)
            .WithMany(x => x.ClaimQueries)
            .HasForeignKey(x => x.ClaimNumber)
            .HasPrincipalKey(x => x.ClaimNumber)
            .OnDelete(DeleteBehavior.Restrict);
    }
}