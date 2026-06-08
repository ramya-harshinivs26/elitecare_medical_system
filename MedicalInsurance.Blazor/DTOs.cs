using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Application.DTO
{
    public class ApiResponse<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public ApiResponse() {}
        public ApiResponse(bool success, string message, T? data = default) 
        {
            Success = success;
            Message = message;
            Data = data;
        }

        public static ApiResponse<T> Failure(string message) => new ApiResponse<T>(false, message, default);
        public static ApiResponse<T> SuccessResponse(T data, string message) => new ApiResponse<T>(true, message, data);
    }

    public class RegisterDTO
    {
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [Compare(nameof(Password), ErrorMessage = "Passwords do not match")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Insuree";
    }

    public class LoginDTO
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class AuthResponseDTO
    {
        public bool Success { get; set; }
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string UserRole { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? InsureeNumber { get; set; }
        public string? HospitalCode { get; set; }
    }

    public class ForgotPasswordDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class ResetPasswordDTO
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Token { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string NewPassword { get; set; } = string.Empty;
    }

    public class ClaimCreationDTO
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public BloodType BloodGroup { get; set; } 
        public MaritalStatus MaritalStatus { get; set; } 
        public string PhoneNumber { get; set; } = string.Empty;
        public string AlternatePhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public RelationshipType EmergencyContactRelationship { get; set; } 
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }

    public class CreateInsureeDTO
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public BloodType BloodGroup { get; set; } 
        public MaritalStatus MaritalStatus { get; set; } 
        public string PhoneNumber { get; set; } = string.Empty;
        public string AlternatePhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public RelationshipType EmergencyContactRelationship { get; set; } 
        public string EmergencyContactPhone { get; set; } = string.Empty;
    }

    public class InsureeResponseDTO
    {
        public string InsureeNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; } 
        public BloodType BloodGroup { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string AlternatePhoneNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public RelationshipType EmergencyContactRelationship { get; set; }
        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public List<string> PolicyNumbers { get; set; } = new List<string>();
    }

    public class UpdateInsureeDTO
    {
        public string InsureeNumber { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public BloodType BloodGroup { get; set; }
        public MaritalStatus MaritalStatus { get; set; }
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string AlternatePhoneNumber { get; set; } = string.Empty;
        public string EmergencyContactName { get; set; } = string.Empty;
        public string EmergencyContactPhone { get; set; } = string.Empty;
        public RelationshipType EmergencyContactRelationship { get; set; }
        public IdentityProofType IdentityProofType { get; set; }
        public string IdentityProofNumber { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string AddressLine2 { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class CreateCustomerPolicyDTO
    {
        public string InsureeNumber { get; set; } = string.Empty;
        public string PolicyPlanId { get; set; } = string.Empty;
        public DateTime PolicyStartDate { get; set; }
        public bool IsPremiumPaid { get; set; }
    }

    public class CustomerPolicyResponseDTO
    {
        public string PolicyNumber { get; set; } = string.Empty;
        public string InsureeNumber { get; set; } = string.Empty;
        public string PolicyPlanId { get; set; } = string.Empty;
        public DateTime PolicyStartDate { get; set; }
        public DateTime PolicyEndDate { get; set; }
        public DateTime WaitingPeriodEndDate { get; set; }
        public decimal PremiumAmount { get; set; }
        public bool IsPremiumPaid { get; set; }
        public decimal CoverageAmount { get; set; }
        public decimal RemainingCoverageAmount { get; set; }
        public decimal CoPayPercentage { get; set; }
        public decimal DeductibleAmount { get; set; }
        public string PolicyStatus { get; set; } = string.Empty;
        
        // Navigation-like simplified properties for client
        public InsureeResponseDTO? Insuree { get; set; }
        public PolicyPlanResponseDTO? PolicyPlan { get; set; }
    }

    public class PolicyPlanResponseDTO
    {
        public string PolicyPlanId { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public decimal CoverageAmount { get; set; }
        public decimal PremiumAmount { get; set; }
        public int WaitingPeriodMonths { get; set; }
        public decimal RoomRentLimitPerDay { get; set; }
        public bool IsCashlessAvailable { get; set; }
        public string Description { get; set; } = string.Empty;
    }

    public class CreateMedicalHistoryDTO
    {
        public string InsureeNumber { get; set; } = string.Empty;
        public DiagnosisType DiagnosisType { get; set; }
        public string DiseaseName { get; set; } = string.Empty;
        public DateTime DiagnosisDate { get; set; }
        public bool IsChronicDisease { get; set; }
        public bool IsUnderMedication { get; set; }
        public string? MedicationDetails { get; set; }
        public bool IsSurgeryPerformed { get; set; }
        public string? SurgeryDetails { get; set; }
        public DateTime? SurgeryDate { get; set; }
        public string? Allergies { get; set; }
        public string? FamilyMedicalHistory { get; set; }
        public string? DoctorRemarks { get; set; }
    }

    public class MedicalHistoryResponseDTO
    {
        public int MedicalHistoryId { get; set; }
        public string InsureeNumber { get; set; } = string.Empty;
        public string DiagnosisType { get; set; } = string.Empty;
        public string DiseaseName { get; set; } = string.Empty;
        public DateTime DiagnosedDate { get; set; }
        public bool IsChronicDisease { get; set; }
        public bool IsUnderMedication { get; set; }
        public string? MedicationDetails { get; set; }
        public bool IsSurgeryPerformed { get; set; }
        public string? SurgeryDetails { get; set; }
        public DateTime? SurgeryDate { get; set; }
        public string? Allergies { get; set; }
        public string? FamilyMedicalHistory { get; set; }
        public string? DoctorRemarks { get; set; }
    }

    public class CreateClaimDTO
    {
        public string PolicyNumber { get; set; } = string.Empty;
        public string InsureeNumber { get; set; } = string.Empty;
        public string HospitalName { get; set; } = string.Empty;
        public string HospitalCode { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime DischargeDate { get; set; }
        public string Diagnosis { get; set; } = string.Empty;
        public string TreatmentDescription { get; set; } = string.Empty;
        public decimal ClaimAmount { get; set; }
        public ClaimType ClaimType { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }

    public class ClaimResponseDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public string PolicyNumber { get; set; } = string.Empty;
        public string InsureeNumber { get; set; } = string.Empty;
        public decimal ClaimAmount { get; set; }
        public ClaimStatus ClaimStatus { get; set; }
        public DateTime ClaimDate { get; set; }
        public string HospitalName { get; set; } = string.Empty;
        public DateTime? SubmissionDate { get; set; }
        public string HospitalCode { get; set; } = string.Empty;
    }

    public class ClaimDocumentResponseDTO
    {
        public int ClaimDocumentId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public DocumentType DocumentType { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string OriginalFileName { get; set; } = string.Empty;
    }

    public class AssignClaimReviewDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public string ReviewerUserId { get; set; } = string.Empty;
        public string AssignedByUserId { get; set; } = string.Empty;
    }

    public class ApproveClaimDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public decimal ApprovedAmount { get; set; }
        public string? Remarks { get; set; }
        public string ReviewerUserId { get; set; } = string.Empty;
    }

    public class PartialApproveClaimDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public decimal RequestedAmount { get; set; }
        public decimal ApprovedAmount { get; set; }
        public string Remarks { get; set; } = string.Empty;
        public string ReviewerUserId { get; set; } = string.Empty;
    }

    public class RejectClaimDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public string RejectionReason { get; set; } = string.Empty;
        public string ReviewerUserId { get; set; } = string.Empty;
    }

    public class ClaimReviewResponseDTO
    {
        public int ClaimReviewId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string ReviewerUserId { get; set; } = string.Empty;
        public string ReviewStatus { get; set; } = string.Empty;
        public string Decision { get; set; } = string.Empty;
        public decimal ApprovedAmount { get; set; }
        public string ReviewRemarks { get; set; } = string.Empty;
        public DateTime ReviewDate { get; set; }
    }

    public class CreateHospitalDTO
    {
        public string HospitalCode { get; set; } = string.Empty;
        public string HospitalName { get; set; } = string.Empty;
        public string RegistrationNumber { get; set; } = string.Empty;
        public string ContactPerson { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string AddressLine1 { get; set; } = string.Empty;
        public string? AddressLine2 { get; set; }
        public string City { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }

    public class UpdateHospitalDTO : CreateHospitalDTO
    {
        public int HospitalId { get; set; }
        public bool IsActive { get; set; }
    }

    public class HospitalResponseDTO : CreateHospitalDTO
    {
        public int HospitalId { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreateHospitalUserDTO
    {
        public int HospitalId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class HospitalUserResponseDTO
    {
        public int HospitalUserId { get; set; }
        public int HospitalId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Designation { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public string HospitalName { get; set; } = string.Empty;
    }

    public class DocumentVerificationDTO 
    {
        public int ClaimDocumentId { get; set; }
        public DocumentVerificationStatus VerificationStatus { get; set; }
        public string? Remarks { get; set; }
        public string VerifiedByUserId { get; set; } = string.Empty;
    }

    public class RaiseClaimQueryDTO
    {
        public string ClaimNumber { get; set; } = string.Empty;
        public string QueryText { get; set; } = string.Empty;
        public string RaisedByUserId{ get; set; } = string.Empty;
    }

    public class RespondClaimQueryDTO
    {
        public int ClaimQueryId { get; set; }
        public string ResponseText { get; set; } = string.Empty;
        public string RespondedByUserId { get; set; } = string.Empty;
    }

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

    public class PendingClaimQueryDTO
    {
        public int ClaimQueryId { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public decimal ClaimAmount { get; set; }
        public string QueryText { get; set; } = string.Empty;
        public DateTime QueryRaisedDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class PolicyBenefitDTO
    {
        public string PolicyBenefitId { get; set; } = string.Empty;
        public string BenefitName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class PolicyExclusionDTO
    {
        public string PolicyExclusionId { get; set; } = string.Empty;
        public string ExclusionName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class PolicyPlanDTO
    {
        public string PolicyPlanId { get; set; } = string.Empty;
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string PolicySubCategoryId { get; set; } = string.Empty;
        public string PlanCode { get; set; } = string.Empty;
        public string PlanName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal BasePremiumAmount { get; set; }
        public decimal CoverageAmount { get; set; }
        public int PolicyDurationMonths { get; set; }
        public decimal CoPayPercentage { get; set; }
        public decimal DeductibleAmount { get; set; }
        public int MinAgeEligible { get; set; }
        public int MaxAgeEligible { get; set; }
        public int VersionNumber { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public List<PolicyBenefitDTO> Benefits { get; set; } = new();
        public List<PolicyExclusionDTO> Exclusions { get; set; } = new();
    }

    public class CreatePolicyPlanDTO
    {
        [Required]
        public string PolicyCategoryId { get; set; } = string.Empty;
        [Required]
        public string PolicySubCategoryId { get; set; } = string.Empty;

        [Required]
        public string PlanCode { get; set; } = string.Empty;

        [Required]
        public string PlanName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal BasePremiumAmount { get; set; }

        [Range(0, double.MaxValue)]
        public decimal CoverageAmount { get; set; }

        [Range(1, 1200)]
        public int PolicyDurationMonths { get; set; }

        [Range(0, 100)]
        public decimal CoPayPercentage { get; set; }

        [Range(0, double.MaxValue)]
        public decimal DeductibleAmount { get; set; }

        [Range(0, 150)]
        public int MinAgeEligible { get; set; }

        [Range(0, 150)]
        public int MaxAgeEligible { get; set; }

        public List<PolicyBenefitDTO> Benefits { get; set; } = new();
        public List<PolicyExclusionDTO> Exclusions { get; set; } = new();
    }

    public class UpdatePolicyPlanDTO : CreatePolicyPlanDTO
    {
        [Required]
        public string PolicyPlanId { get; set; } = string.Empty;
    }

    public class PolicyCategoryDTO
    {
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class PolicySubCategoryDTO
    {
        public string PolicySubCategoryId { get; set; } = string.Empty;
        public string PolicyCategoryId { get; set; } = string.Empty;
        public string SubCategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class CreatePolicyCategoryDTO
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }

    public class CreatePolicySubCategoryDTO
    {
        [Required]
        public string PolicyCategoryId { get; set; } = string.Empty;
        [Required]
        public string SubCategoryName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
