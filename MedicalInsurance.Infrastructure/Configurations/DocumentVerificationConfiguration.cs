using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations;

/// <summary>
/// Entity configuration for document verification.
/// </summary>
public class DocumentVerificationConfiguration
    : IEntityTypeConfiguration<DocumentVerificationEntity>
{
    public void Configure(
        EntityTypeBuilder<DocumentVerificationEntity> builder)
    {
        builder.ToTable("DocumentVerifications");

        builder.HasKey(x => x.DocumentVerificationId);

        builder.Property(x => x.DocumentVerificationId)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.VerifiedByUserId)
            .HasMaxLength(100);

        builder.Property(x => x.Remarks)
            .HasMaxLength(1000);

        builder.Property(x => x.VerificationStatus)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(x => x.CreatedDate)
            .IsRequired();

       /* builder.HasIndex(x => x.ClaimDocumentId)
            .IsUnique();*/

        builder.HasOne(x => x.ClaimDocument)
            .WithMany(x => x.DocumentVerifications)
            .HasForeignKey(x => x.ClaimDocumentId)
             .OnDelete(DeleteBehavior.Cascade);
    }
}