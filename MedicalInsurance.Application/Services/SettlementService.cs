using MedicalInsurance.Application.Common;
using MedicalInsurance.Application.DTOs.Settlement;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Services;

public class SettlementService : ISettlementService
{
    private readonly ISettlementRepository _repository;

    public SettlementService(ISettlementRepository repository)
    {
        _repository = repository;
    }

    public async Task<ApiResponse<SettlementResponseDTO>> ProcessSettlementAsync(ProcessSettlementDTO dto, string processedBy)
    {
        var claim = await _repository.GetClaimForSettlementAsync(dto.ClaimNumber);

        if (claim == null)
        {
            return ApiResponse<SettlementResponseDTO>.Failure("Claim not found.");
        }

        if (claim.ClaimStatus != MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Approved)
        {
            return ApiResponse<SettlementResponseDTO>.Failure("Only approved claims can be settled.");
        }

        if (claim.Settlement != null)
        {
            return ApiResponse<SettlementResponseDTO>.Failure("Settlement has already been processed for this claim.");
        }

        // Validate settlement amount against approved claim amount
        // Assuming ClaimAmount is the approved amount, or there is another field. 
        // We'll validate it doesn't exceed the original claim amount.
        if (dto.SettlementAmount > claim.ClaimAmount)
        {
            return ApiResponse<SettlementResponseDTO>.Failure("Settlement amount cannot exceed the approved claim amount.");
        }

        if (claim.CustomerPolicy != null)
        {
            if (dto.SettlementAmount > claim.CustomerPolicy.RemainingCoverageAmount)
            {
                return ApiResponse<SettlementResponseDTO>.Failure("Settlement amount cannot exceed the remaining policy coverage.");
            }
            claim.CustomerPolicy.RemainingCoverageAmount -= dto.SettlementAmount;
        }

        claim.ClaimStatus = MedicalInsuranceClaim.Domain.Enums.ClaimStatus.Settled;
        claim.ModifiedDate = DateTime.UtcNow;

        var settlement = new SettlementEntity
        {
            SettlementNumber = $"SET-{DateTime.UtcNow:yyyyMMddHHmmss}-{new Random().Next(100, 999)}",
            ClaimNumber = claim.ClaimNumber,
            PolicyNumber = claim.PolicyNumber,
            SettlementAmount = dto.SettlementAmount,
            SettlementDate = DateTime.UtcNow,
            SettlementStatus = SettlementStatus.Processed,
            TransactionReference = $"TRX-{Guid.NewGuid().ToString().Substring(0, 8).ToUpper()}",
            Remarks = dto.Remarks,
            CreatedDate = DateTime.UtcNow
        };

        await _repository.CreateSettlementAsync(settlement);

        return ApiResponse<SettlementResponseDTO>.SuccessResponse(new SettlementResponseDTO
        {
            SettlementNumber = settlement.SettlementNumber,
            ClaimNumber = settlement.ClaimNumber,
            PolicyNumber = settlement.PolicyNumber,
            SettlementAmount = settlement.SettlementAmount,
            SettlementDate = settlement.SettlementDate,
            SettlementStatus = settlement.SettlementStatus.ToString(),
            TransactionReference = settlement.TransactionReference,
            Remarks = settlement.Remarks
        }, "Settlement processed successfully.");
    }

    public async Task<ApiResponse<SettlementResponseDTO>> GetSettlementByClaimIdAsync(string claimNumber)
    {
        var settlement = await _repository.GetSettlementByClaimNumberAsync(claimNumber);

        if (settlement == null)
        {
            return ApiResponse<SettlementResponseDTO>.Failure("Settlement not found for the given claim.");
        }

        return ApiResponse<SettlementResponseDTO>.SuccessResponse(new SettlementResponseDTO
        {
            SettlementNumber = settlement.SettlementNumber,
            ClaimNumber = settlement.ClaimNumber,
            PolicyNumber = settlement.PolicyNumber,
            SettlementAmount = settlement.SettlementAmount,
            SettlementDate = settlement.SettlementDate,
            SettlementStatus = settlement.SettlementStatus.ToString(),
            TransactionReference = settlement.TransactionReference,
            Remarks = settlement.Remarks
        }, "Settlement retrieved successfully.");
    }
}
