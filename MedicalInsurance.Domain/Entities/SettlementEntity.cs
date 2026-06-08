using MedicalInsurance.Domain.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MedicalInsurance.Domain.Entities;

public class SettlementEntity : BaseEntity
{
    [Key]
    public int SettlementId { get; set; }

    [Required]
    public string SettlementNumber { get; set; } = string.Empty;

    [Required]
    public string ClaimNumber { get; set; } = string.Empty;

    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    public decimal SettlementAmount { get; set; }

    [Required]
    public DateTime SettlementDate { get; set; }

    [Required]
    public SettlementStatus SettlementStatus { get; set; }

    public string TransactionReference { get; set; } = string.Empty;

    public string Remarks { get; set; } = string.Empty;

    // Navigation property
    public ClaimEntity Claim { get; set; } = null!;
}
