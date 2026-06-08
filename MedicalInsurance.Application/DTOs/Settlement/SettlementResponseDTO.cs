using System;

namespace MedicalInsurance.Application.DTOs.Settlement;

public class SettlementResponseDTO
{
    public string SettlementNumber { get; set; } = string.Empty;
    public string ClaimNumber { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public decimal SettlementAmount { get; set; }
    public DateTime SettlementDate { get; set; }
    public string SettlementStatus { get; set; } = string.Empty;
    public string TransactionReference { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}
