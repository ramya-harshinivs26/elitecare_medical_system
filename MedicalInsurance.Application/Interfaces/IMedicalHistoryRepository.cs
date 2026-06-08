using MedicalInsurance.Domain.Entities;

namespace MedicalInsurance.Application.Interfaces;

public interface IMedicalHistoryRepository
{
    Task AddAsync(
         MedicalHistoryEntity entity);

    Task UpdateAsync(
        MedicalHistoryEntity entity);

    Task DeleteAsync(
        MedicalHistoryEntity entity);

    Task<MedicalHistoryEntity?>
        GetByIdAsync(
            int medicalHistoryId);

    Task<List<MedicalHistoryEntity>>
        GetByInsureeNumberAsync(
            string insureeNumber);
}