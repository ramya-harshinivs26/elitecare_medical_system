using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace MedicalInsurance.Infrastructure.Configurations
{
    public class ClaimDocumentConfiguration
        : IEntityTypeConfiguration<ClaimDocument>
    {
        public void Configure(
            EntityTypeBuilder<ClaimDocument> builder)
        {
            builder.ToTable("ClaimDocuments");

            builder.HasKey(x => x.ClaimDocumentId);

            builder.Property(x => x.ClaimNumber)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.FileName)
                .HasMaxLength(255)
                .IsRequired();

            builder.Property(
            x => x.OriginalFileName)
            .HasMaxLength(255)
            .IsRequired(); 

            builder.Property(x => x.FilePath)
                .HasMaxLength(500)
                .IsRequired();
            builder.Property(
            x => x.ContentType)
            .HasMaxLength(100)
            .IsRequired();

            builder.HasIndex(
                x => x.ClaimNumber);

            builder.HasOne(x => x.Claim)
                .WithMany(x => x.ClaimDocuments)
                .HasForeignKey(x => x.ClaimNumber)
                .HasPrincipalKey(x => x.ClaimNumber)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}