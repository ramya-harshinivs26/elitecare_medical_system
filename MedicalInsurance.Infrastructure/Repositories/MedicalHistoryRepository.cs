using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace MedicalInsurance.Infrastructure.Repositories;

public class MedicalHistoryRepository
    : IMedicalHistoryRepository
{
    private readonly MedicalInsuranceDbContext _context;

    public MedicalHistoryRepository(
        MedicalInsuranceDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(
        MedicalHistoryEntity entity)
    {
        await _context.MedicalHistories
            .AddAsync(entity);

        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(
        MedicalHistoryEntity entity)
    {
        _context.MedicalHistories
            .Update(entity);

        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(
        MedicalHistoryEntity entity)
    {
        _context.MedicalHistories
            .Remove(entity);

        await _context.SaveChangesAsync();
    }

    public async Task<MedicalHistoryEntity?>
        GetByIdAsync(
            int medicalHistoryId)
    {
        return await _context.MedicalHistories
            .FirstOrDefaultAsync(
                x => x.MedicalHistoryId ==
                     medicalHistoryId);
    }

    public async Task<List<MedicalHistoryEntity>>
        GetByInsureeNumberAsync(
            string insureeNumber)
    {
        return await _context.MedicalHistories
            .Where(x =>
                x.InsureeNumber ==
                insureeNumber)
            .OrderByDescending(x =>
                x.DiagnosisDate)
            .ToListAsync();
    }

    public async Task<bool> ExistsAsync(
        int medicalHistoryId)
    {
        return await _context.MedicalHistories
            .AnyAsync(x =>
                x.MedicalHistoryId ==
                medicalHistoryId);
    }
}