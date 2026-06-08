using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

/// <summary>
/// Integration tests for <see cref="MedicalHistoryRepository"/> using EF Core InMemory database.
/// Validates medical history creation and retrieval operations.
/// </summary>
public class MedicalHistoryRepositoryTests
{
    /// <summary>
    /// Creates a new <see cref="MedicalInsuranceDbContext"/> backed by an isolated InMemory database.
    /// </summary>
    private static MedicalInsuranceDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new MedicalInsuranceDbContext(options);
    }

    /// <summary>
    /// Tests that <see cref="MedicalHistoryRepository.AddAsync"/> persists a medical history entity.
    /// </summary>
    [Fact]
    public async Task AddAsync_ShouldPersistMedicalHistory()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new MedicalHistoryRepository(context);

        var entity = new MedicalHistoryEntity
        {
            InsureeNumber = "INS-2026-000001",
            DiseaseName = "Hypertension",
            DiagnosisDate = new DateTime(2020, 1, 15),
            IsChronicDisease = true,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };

        // Act
        await repo.AddAsync(entity);

        // Assert
        var saved = await context.MedicalHistories
            .FirstOrDefaultAsync(m => m.InsureeNumber == "INS-2026-000001");
        saved.Should().NotBeNull();
        saved!.DiseaseName.Should().Be("Hypertension");
    }

    /// <summary>
    /// Tests that <see cref="MedicalHistoryRepository.GetByInsureeNumberAsync"/> 
    /// returns all medical history records for a given insuree.
    /// </summary>
    [Fact]
    public async Task GetByInsureeNumberAsync_ReturnsAllRecordsForInsuree()
    {
        // Arrange
        await using var context = CreateContext();
        context.MedicalHistories.AddRange(
            new MedicalHistoryEntity
            {
                InsureeNumber = "INS-2026-000002",
                DiseaseName = "Diabetes",
                DiagnosisDate = new DateTime(2018, 5, 10),
                IsChronicDisease = true,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            },
            new MedicalHistoryEntity
            {
                InsureeNumber = "INS-2026-000002",
                DiseaseName = "Asthma",
                DiagnosisDate = new DateTime(2019, 3, 20),
                IsChronicDisease = false,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            },
            new MedicalHistoryEntity
            {
                InsureeNumber = "INS-2026-000099",
                DiseaseName = "Fever",
                DiagnosisDate = new DateTime(2021, 7, 1),
                IsChronicDisease = false,
                CreatedDate = DateTime.UtcNow,
                IsActive = true
            });
        await context.SaveChangesAsync();

        var repo = new MedicalHistoryRepository(context);

        // Act
        var result = await repo.GetByInsureeNumberAsync("INS-2026-000002");

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(m => m.InsureeNumber.Should().Be("INS-2026-000002"));
    }

    /// <summary>
    /// Tests that <see cref="MedicalHistoryRepository.GetByInsureeNumberAsync"/> 
    /// returns an empty list when no records exist for the insuree.
    /// </summary>
    [Fact]
    public async Task GetByInsureeNumberAsync_WhenNoRecords_ReturnsEmpty()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new MedicalHistoryRepository(context);

        // Act
        var result = await repo.GetByInsureeNumberAsync("INS-NONEXISTENT");

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that <see cref="MedicalHistoryRepository.GetByIdAsync"/> 
    /// returns the medical history record when found by ID.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WhenFound_ReturnsRecord()
    {
        // Arrange
        await using var context = CreateContext();
        var entity = new MedicalHistoryEntity
        {
            InsureeNumber = "INS-2026-000003",
            DiseaseName = "Back Pain",
            DiagnosisDate = new DateTime(2022, 9, 5),
            IsChronicDisease = false,
            CreatedDate = DateTime.UtcNow,
            IsActive = true
        };
        context.MedicalHistories.Add(entity);
        await context.SaveChangesAsync();

        var repo = new MedicalHistoryRepository(context);

        // Act
        var result = await repo.GetByIdAsync(entity.MedicalHistoryId);

        // Assert
        result.Should().NotBeNull();
        result!.DiseaseName.Should().Be("Back Pain");
    }

    /// <summary>
    /// Tests that <see cref="MedicalHistoryRepository.GetByIdAsync"/> 
    /// returns null when no record exists with the given ID.
    /// </summary>
    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange
        await using var context = CreateContext();
        var repo = new MedicalHistoryRepository(context);

        // Act
        var result = await repo.GetByIdAsync(9999);

        // Assert
        result.Should().BeNull();
    }
}
