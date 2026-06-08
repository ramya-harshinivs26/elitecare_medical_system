using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using MedicalInsurance.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Tests.Infrastructure;

public class InsureeRepositoryTests : IDisposable
{
    private readonly MedicalInsuranceDbContext _context;
    private readonly InsureeRepository _repository;

    public InsureeRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<MedicalInsuranceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;
            
        _context = new MedicalInsuranceDbContext(options);
        _repository = new InsureeRepository(_context);
    }

    [Fact]
    public async Task AddAsync_ShouldAddInsuree()
    {
        var insuree = new InsureeEntity
        {
            InsureeNumber = "INS-123",
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com"
        };

        await _repository.AddAsync(insuree);

        var result = await _context.Insurees.FirstOrDefaultAsync(c => c.InsureeNumber == "INS-123");
        result.Should().NotBeNull();
        result!.Email.Should().Be("john@example.com");
    }

    [Fact]
    public async Task GetByEmailAsync_ShouldReturnInsuree()
    {
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-1", Email = "test@test.com", FirstName = "A", LastName = "B" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByEmailAsync("test@test.com");

        result.Should().NotBeNull();
        result!.InsureeNumber.Should().Be("INS-1");
    }

    [Fact]
    public async Task GetByPhoneNumberAsync_ShouldReturnInsuree()
    {
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-2", PhoneNumber = "1234567890", FirstName = "A", LastName = "B" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByPhoneNumberAsync("1234567890");

        result.Should().NotBeNull();
        result!.InsureeNumber.Should().Be("INS-2");
    }

    [Fact]
    public async Task GetByIdentityProofNumberAsync_ShouldReturnInsuree()
    {
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-3", IdentityProofNumber = "ID-123", FirstName = "A", LastName = "B" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdentityProofNumberAsync("ID-123");

        result.Should().NotBeNull();
        result!.InsureeNumber.Should().Be("INS-3");
    }

    [Fact]
    public async Task GetByInsureeNumberAsync_ShouldReturnInsuree()
    {
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-4", FirstName = "A", LastName = "B" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetByInsureeNumberAsync("INS-4");

        result.Should().NotBeNull();
        result!.FirstName.Should().Be("A");
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateInsuree()
    {
        var insuree = new InsureeEntity { InsureeNumber = "INS-5", FirstName = "Old", LastName = "B" };
        await _context.Insurees.AddAsync(insuree);
        await _context.SaveChangesAsync();

        insuree.FirstName = "New";
        await _repository.UpdateAsync(insuree);

        var updated = await _context.Insurees.FirstOrDefaultAsync(c => c.InsureeNumber == "INS-5");
        updated!.FirstName.Should().Be("New");
    }

    [Fact]
    public async Task GetLatestInsureeNumberAsync_ShouldReturnLatest()
    {
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-100", FirstName = "A", LastName = "B" });
        await _context.Insurees.AddAsync(new InsureeEntity { InsureeNumber = "INS-200", FirstName = "A", LastName = "B" });
        await _context.SaveChangesAsync();

        var result = await _repository.GetLatestInsureeNumberAsync();

        result.Should().Be("INS-200");
    }

    public void Dispose()
    {
        _context.Database.EnsureDeleted();
        _context.Dispose();
    }
}
