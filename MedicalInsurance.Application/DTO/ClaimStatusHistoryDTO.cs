namespace MedicalInsurance.Application.DTOs
{
    /// <summary>
    /// Represents claim status history information.
    /// </summary>
    public class ClaimStatusHistoryDTO
    {
        public int ClaimStatusHistoryId { get; set; }

        public string ClaimNumber { get; set; } = string.Empty;

        public string OldStatus { get; set; } = string.Empty;

        public string NewStatus { get; set; } = string.Empty;

        public string ChangedBy { get; set; } = string.Empty;

        public DateTime ChangedDate { get; set; }

        public string? Remarks { get; set; }
    }
}