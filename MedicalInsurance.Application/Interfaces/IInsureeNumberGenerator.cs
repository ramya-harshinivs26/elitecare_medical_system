namespace MedicalInsurance.Application.Interfaces
{
    public interface IInsureeNumberGenerator
    {
        Task<string> GenerateAsync(CancellationToken cancellationToken);
    }
}