namespace MedicalInsurance.Application.DTO
{
    public class ClaimQueryDTO
    {
        public int ClaimQueryId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string QueryText { get; set; } = string.Empty;
        public string? ResponseText { get; set; }
        public DateTime QueryRaisedDate { get; set; }
        public DateTime? ResponseDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
