namespace MedicalInsurance.Application.DTO
{
    public class CreateCustomerPolicyDTO
    {
        public string InsureeNumber { get; set; }
            = string.Empty;

        public string PolicyPlanId { get; set; }
            = string.Empty;

        public DateTime PolicyStartDate { get; set; }

        public bool IsPremiumPaid { get; set; }
    }
}