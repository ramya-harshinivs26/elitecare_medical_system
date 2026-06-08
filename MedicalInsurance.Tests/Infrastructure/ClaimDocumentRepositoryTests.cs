using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

public class ClaimDocumentRepositoryTests : IDisposable
{
    private readonly MedicalInsuranceDbContext _context;
    private readonly ClaimDocumentRepository _repository;

    public ClaimDocumentRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _context = new MedicalInsuranceDbContext(options);
        _repository = new ClaimDocumentRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddDocument()
    {
        var document = new ClaimDocument
        {
            ClaimNumber = "CLM-123",
            FileName = "Invoice.pdf",
            DocumentType = MedicalInsurance.Domain.Enums.DocumentType.HospitalBill,
            ContentType = "application/pdf"
        };

        await _repository.AddAsync(document, CancellationToken.None);
        await _repository.SaveChangesAsync(CancellationToken.None);

        var result = await _context.ClaimDocuments.FirstOrDefaultAsync(c => c.ClaimNumber == "CLM-123");
        result.Should().NotBeNull();
        result!.FileName.Should().Be("Invoice.pdf");
    }

    [Fact]
    public async Task GetByClaimNumberAsync_ShouldReturnDocuments()
    {
        await _context.ClaimDocuments.AddAsync(new ClaimDocument { ClaimNumber = "CLM-1", FileName = "A.pdf" });
        await _context.ClaimDocuments.AddAsync(new ClaimDocument { ClaimNumber = "CLM-1", FileName = "B.pdf" });
        await _context.ClaimDocuments.AddAsync(new ClaimDocument { ClaimNumber = "CLM-2", FileName = "C.pdf" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByClaimNumberAsync("CLM-1", CancellationToken.None);

        result.Should().HaveCount(2);
        result.Should().OnlyContain(d => d.ClaimNumber == "CLM-1");
    }

    [Fact]
    public async Task GetByIdAsync_ShouldReturnDocument()
    {
        var document = new ClaimDocument { ClaimDocumentId = 10, ClaimNumber = "CLM-1" };
        await _context.ClaimDocuments.AddAsync(document);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(10, CancellationToken.None);

        result.Should().NotBeNull();
        result!.ClaimNumber.Should().Be("CLM-1");
    }

    [Fact]
    public async Task DeleteAsync_ShouldRemoveDocument()
    {
        var document = new ClaimDocument { ClaimDocumentId = 20, ClaimNumber = "CLM-3" };
        await _context.ClaimDocuments.AddAsync(document);
        await _context.SaveChangesAsync();

        await _repository.DeleteAsync(document, CancellationToken.None);
        await _repository.SaveChangesAsync(CancellationToken.None);

        var result = await _context.ClaimDocuments.FirstOrDefaultAsync(d => d.ClaimDocumentId == 20);
        result.Should().BeNull();
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
