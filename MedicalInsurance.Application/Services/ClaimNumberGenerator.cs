using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using Microsoft.Extensions.Logging;

namespace MedicalInsurance.Application.Services;

public class ClaimNumberGenerator : IClaimNumberGenerator
{
    private readonly IClaimRepository _claimRepository;
    private readonly ILogger<ClaimNumberGenerator> _logger;

    public ClaimNumberGenerator(
        IClaimRepository claimRepository,
        ILogger<ClaimNumberGenerator> logger)
    {
        _claimRepository = claimRepository;
        _logger = logger;
    }

    public async Task<string> GenerateAsync(
        CancellationToken cancellationToken = default)
    {
        var currentYear = DateTime.UtcNow.Year;

        var latestClaim =
            await _claimRepository
                .GetLatestClaimAsync(cancellationToken);

        int nextSequence = 1;

        if (latestClaim != null &&
            !string.IsNullOrWhiteSpace(
                latestClaim.ClaimNumber))
        {
            try
            {
                var parts =
                    latestClaim.ClaimNumber.Split('-');

                /*
                 Expected:
                 CLM-2026-000001
                 [0] CLM
                 [1] 2026
                 [2] 000001
                */

                if (parts.Length == 3 &&
                    int.TryParse(parts[2], out int sequence))
                {
                    nextSequence = sequence + 1;
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(
                    ex,
                    "Invalid claim number format encountered: {ClaimNumber}",
                    latestClaim.ClaimNumber);

                nextSequence = 1;
            }
        }

        string claimNumber =
            $"CLM-{currentYear}-{nextSequence:D6}";

        _logger.LogInformation(
            "Generated Claim Number: {ClaimNumber}",
            claimNumber);

        return claimNumber;
    }
}