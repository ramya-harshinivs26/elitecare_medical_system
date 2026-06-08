using AutoMapper;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.DTOs;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
//using MedicalInsurance.Application.Interfaces.Services;
using MedicalInsurance.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MedicalInsurance.Application.Services;

public class ClaimStatusHistoryService
    : IClaimStatusHistoryService
{
    private readonly IClaimStatusHistoryRepository
        _historyRepository;

    private readonly IMapper _mapper;

    private readonly ILogger<ClaimStatusHistoryService>
        _logger;

    public ClaimStatusHistoryService(
        IClaimStatusHistoryRepository historyRepository,
        IMapper mapper,
        ILogger<ClaimStatusHistoryService> logger)
    {
        _historyRepository = historyRepository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task AddHistoryAsync(
        string claimNumber,
        string oldStatus,
        string newStatus,
        string changedBy,
        string remarks)
    {
        var history = new ClaimStatusHistory
        {
            ClaimNumber = claimNumber,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedBy = changedBy,
            ChangedDate = DateTime.UtcNow,
            Remarks = remarks
        };

        await _historyRepository.AddAsync(history);

        await _historyRepository.SaveChangesAsync();

        _logger.LogInformation(
            "Claim status history added for {ClaimNumber}",
            claimNumber);
    }

    public async Task<IEnumerable<ClaimStatusHistoryDTO>>
        GetByClaimNumberAsync(string claimNumber)
    {
        var historyRecords =
            await _historyRepository
                .GetByClaimNumberAsync(claimNumber);

        return _mapper.Map<
            IEnumerable<ClaimStatusHistoryDTO>>
            (historyRecords);
    }
}
