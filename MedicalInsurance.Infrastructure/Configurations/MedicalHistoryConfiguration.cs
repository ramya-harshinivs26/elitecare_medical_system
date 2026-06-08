using MedicalInsurance.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class MedicalHistoryConfiguration
    : IEntityTypeConfiguration<MedicalHistoryEntity>
{
    public void Configure(
        EntityTypeBuilder<MedicalHistoryEntity> builder)
    {
        builder.HasKey(
            x => x.MedicalHistoryId);

        builder.Property(
            x => x.DiseaseName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(
            x => x.DiagnosisType)
            .HasConversion<int>();

        builder.HasOne(
            x => x.Insuree)
            .WithMany(
                x => x.MedicalHistories)
            .HasForeignKey(
                x => x.InsureeNumber)
            .HasPrincipalKey(
                x => x.InsureeNumber);
    }
}
