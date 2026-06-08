using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Application.DTOs.Settlement;

public class ProcessSettlementDTO
{
    [Required]
    public string ClaimNumber { get; set; } = string.Empty;

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Settlement amount must be greater than zero.")]
    public decimal SettlementAmount { get; set; }

    [Required]
    public string TransactionReference { get; set; } = string.Empty;

    public string Remarks { get; set; } = string.Empty;
}
