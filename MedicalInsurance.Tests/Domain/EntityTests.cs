using FluentAssertions;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;

namespace MedicalInsurance.Tests.Domain;

/// <summary>
/// Contains unit tests for all domain entities in the MedicalInsurance system.
/// Validates property setters, default values, and collection initializations.
/// </summary>
public class EntityTests
{
    // ─────────────────────────────────────────────────────────────────────────
    // BaseEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Concrete subclass used to exercise <see cref="BaseEntity"/> in tests
    /// without needing a real entity.
    /// </summary>
    private sealed class ConcreteEntity : BaseEntity { }

    /// <summary>
    /// Verifies that a freshly constructed <see cref="BaseEntity"/> defaults
    /// <see cref="BaseEntity.IsActive"/> to <c>true</c>.
    /// </summary>
    [Fact]
    public void BaseEntity_DefaultIsActive_IsTrue()
    {
        // Arrange & Act
        var entity = new ConcreteEntity();

        // Assert
        entity.IsActive.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="BaseEntity.CreatedDate"/> starts as the default
    /// <see cref="DateTime"/> value (i.e. has not been assigned explicitly).
    /// </summary>
    [Fact]
    public void BaseEntity_DefaultCreatedDate_IsDefaultDateTime()
    {
        // Arrange & Act
        var entity = new ConcreteEntity();

        // Assert
        entity.CreatedDate.Should().Be(default(DateTime));
    }

    /// <summary>
    /// Verifies that <see cref="BaseEntity.UpdatedDate"/> is <c>null</c> by default.
    /// </summary>
    [Fact]
    public void BaseEntity_DefaultUpdatedDate_IsNull()
    {
        // Arrange & Act
        var entity = new ConcreteEntity();

        // Assert
        entity.UpdatedDate.Should().BeNull();
    }

    /// <summary>
    /// Verifies that <see cref="BaseEntity.ModifiedDate"/> is <c>null</c> by default.
    /// </summary>
    [Fact]
    public void BaseEntity_DefaultModifiedDate_IsNull()
    {
        // Arrange & Act
        var entity = new ConcreteEntity();

        // Assert
        entity.ModifiedDate.Should().BeNull();
    }

    /// <summary>
    /// Verifies that <see cref="BaseEntity.IsActive"/> can be set to <c>false</c>.
    /// </summary>
    [Fact]
    public void BaseEntity_SetIsActive_RetainsValue()
    {
        // Arrange
        var entity = new ConcreteEntity();

        // Act
        entity.IsActive = false;

        // Assert
        entity.IsActive.Should().BeFalse();
    }

    /// <summary>
    /// Verifies that assigning <see cref="BaseEntity.CreatedDate"/> is reflected correctly.
    /// </summary>
    [Fact]
    public void BaseEntity_SetCreatedDate_RetainsValue()
    {
        // Arrange
        var entity = new ConcreteEntity();
        var date = new DateTime(2024, 1, 15);

        // Act
        entity.CreatedDate = date;

        // Assert
        entity.CreatedDate.Should().Be(date);
    }

    // ─────────────────────────────────────────────────────────────────────────
    // ClaimEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that <see cref="ClaimEntity"/> can be constructed and that
    /// scalar string properties default to <see cref="string.Empty"/>.
    /// </summary>
    [Fact]
    public void ClaimEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var claim = new ClaimEntity();

        // Assert
        claim.ClaimNumber.Should().BeEmpty();
        claim.PolicyNumber.Should().BeEmpty();
        claim.InsureeNumber.Should().BeEmpty();
        claim.HospitalName.Should().BeEmpty();
        claim.HospitalRegistrationNumber.Should().BeEmpty();
        claim.Diagnosis.Should().BeEmpty();
        claim.TreatmentDescription.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that scalar properties on <see cref="ClaimEntity"/> can be set
    /// and that the assigned values are correctly retained.
    /// </summary>
    [Fact]
    public void ClaimEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var admission = new DateTime(2024, 5, 1);
        var discharge = new DateTime(2024, 5, 10);
        var submission = new DateTime(2024, 5, 11);

        // Act
        var claim = new ClaimEntity
        {
            ClaimNumber            = "CLM-001",
            PolicyNumber           = "POL-100",
            InsureeNumber          = "INS-200",
            HospitalName           = "City Hospital",
            HospitalRegistrationNumber = "HR-999",
            AdmissionDate          = admission,
            DischargeDate          = discharge,
            Diagnosis              = "Fever",
            TreatmentDescription   = "IV fluids",
            ClaimAmount            = 50_000m,
            ClaimType              = ClaimType.Cashless,
            ClaimStatus            = ClaimStatus.Submitted,
            SubmissionDate         = submission,
            CoverageAvailableAtClaimTime = 200_000m,
            Remarks                = "Urgent",
            HospitalId             = 7,
            HospitalUserId         = 3,
            ClaimCreatedBy         = "user@hospital.com",
            ClaimCreatedDate       = submission
        };

        // Assert
        claim.ClaimNumber.Should().Be("CLM-001");
        claim.PolicyNumber.Should().Be("POL-100");
        claim.InsureeNumber.Should().Be("INS-200");
        claim.HospitalName.Should().Be("City Hospital");
        claim.HospitalRegistrationNumber.Should().Be("HR-999");
        claim.AdmissionDate.Should().Be(admission);
        claim.DischargeDate.Should().Be(discharge);
        claim.Diagnosis.Should().Be("Fever");
        claim.TreatmentDescription.Should().Be("IV fluids");
        claim.ClaimAmount.Should().Be(50_000m);
        claim.ClaimType.Should().Be(ClaimType.Cashless);
        claim.ClaimStatus.Should().Be(ClaimStatus.Submitted);
        claim.SubmissionDate.Should().Be(submission);
        claim.CoverageAvailableAtClaimTime.Should().Be(200_000m);
        claim.Remarks.Should().Be("Urgent");
        claim.HospitalId.Should().Be(7);
        claim.HospitalUserId.Should().Be(3);
        claim.ClaimCreatedBy.Should().Be("user@hospital.com");
        claim.ClaimCreatedDate.Should().Be(submission);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimEntity.ClaimDocuments"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void ClaimEntity_ClaimDocuments_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var claim = new ClaimEntity();

        // Assert
        claim.ClaimDocuments.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimEntity.ClaimReviews"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void ClaimEntity_ClaimReviews_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var claim = new ClaimEntity();

        // Assert
        claim.ClaimReviews.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimEntity.ClaimQueries"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void ClaimEntity_ClaimQueries_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var claim = new ClaimEntity();

        // Assert
        claim.ClaimQueries.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimEntity.ClaimStatusHistories"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void ClaimEntity_ClaimStatusHistories_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var claim = new ClaimEntity();

        // Assert
        claim.ClaimStatusHistories.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that items can be added to <see cref="ClaimEntity.ClaimDocuments"/>.
    /// </summary>
    [Fact]
    public void ClaimEntity_ClaimDocuments_CanAddItems()
    {
        // Arrange
        var claim = new ClaimEntity();
        var doc   = new ClaimDocument { ClaimNumber = "CLM-001", FileName = "bill.pdf" };

        // Act
        claim.ClaimDocuments.Add(doc);

        // Assert
        claim.ClaimDocuments.Should().ContainSingle()
            .Which.FileName.Should().Be("bill.pdf");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // InsureeEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that all string properties on <see cref="InsureeEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void InsureeEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var insuree = new InsureeEntity();

        // Assert
        insuree.InsureeNumber.Should().BeEmpty();
        insuree.FirstName.Should().BeEmpty();
        insuree.LastName.Should().BeEmpty();
        insuree.PhoneNumber.Should().BeEmpty();
        insuree.AlternatePhoneNumber.Should().BeEmpty();
        insuree.Email.Should().BeEmpty();
        insuree.AddressLine1.Should().BeEmpty();
        insuree.AddressLine2.Should().BeEmpty();
        insuree.City.Should().BeEmpty();
        insuree.State.Should().BeEmpty();
        insuree.PostalCode.Should().BeEmpty();
        insuree.Country.Should().BeEmpty();
        insuree.IdentityProofNumber.Should().BeEmpty();
        insuree.EmergencyContactName.Should().BeEmpty();
        insuree.EmergencyContactPhone.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that scalar properties on <see cref="InsureeEntity"/> can be set
    /// and that the assigned values are correctly retained.
    /// </summary>
    [Fact]
    public void InsureeEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var dob  = new DateTime(1990, 6, 15);
        var regDate = new DateTime(2023, 1, 10);

        // Act
        var insuree = new InsureeEntity
        {
            InsureeNumber          = "INS-001",
            FirstName              = "Aisha",
            LastName               = "Khan",
            DateOfBirth            = dob,
            Gender                 = Gender.Female,
            BloodGroup             = BloodType.APositive,
            MaritalStatus          = MaritalStatus.Married,
            PhoneNumber            = "9876543210",
            AlternatePhoneNumber   = "9123456789",
            Email                  = "aisha@example.com",
            AddressLine1           = "12 Main Street",
            AddressLine2           = "Apt 4B",
            City                   = "Mumbai",
            State                  = "Maharashtra",
            PostalCode             = "400001",
            Country                = "India",
            IdentityProofType      = IdentityProofType.Aadhaar,
            IdentityProofNumber    = "1234-5678-9012",
            RegistrationDate       = regDate,
            EmergencyContactName   = "Rahul Khan",
            EmergencyContactRelationship = RelationshipType.Spouse,
            EmergencyContactPhone  = "9000000001"
        };

        // Assert
        insuree.InsureeNumber.Should().Be("INS-001");
        insuree.FirstName.Should().Be("Aisha");
        insuree.LastName.Should().Be("Khan");
        insuree.DateOfBirth.Should().Be(dob);
        insuree.Gender.Should().Be(Gender.Female);
        insuree.BloodGroup.Should().Be(BloodType.APositive);
        insuree.MaritalStatus.Should().Be(MaritalStatus.Married);
        insuree.PhoneNumber.Should().Be("9876543210");
        insuree.AlternatePhoneNumber.Should().Be("9123456789");
        insuree.Email.Should().Be("aisha@example.com");
        insuree.AddressLine1.Should().Be("12 Main Street");
        insuree.AddressLine2.Should().Be("Apt 4B");
        insuree.City.Should().Be("Mumbai");
        insuree.State.Should().Be("Maharashtra");
        insuree.PostalCode.Should().Be("400001");
        insuree.Country.Should().Be("India");
        insuree.IdentityProofType.Should().Be(IdentityProofType.Aadhaar);
        insuree.IdentityProofNumber.Should().Be("1234-5678-9012");
        insuree.RegistrationDate.Should().Be(regDate);
        insuree.EmergencyContactName.Should().Be("Rahul Khan");
        insuree.EmergencyContactRelationship.Should().Be(RelationshipType.Spouse);
        insuree.EmergencyContactPhone.Should().Be("9000000001");
    }

    /// <summary>
    /// Verifies that <see cref="InsureeEntity.Policies"/> is initialized
    /// to a non-null, empty collection by the constructor.
    /// </summary>
    [Fact]
    public void InsureeEntity_Policies_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var insuree = new InsureeEntity();

        // Assert
        insuree.Policies.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that <see cref="InsureeEntity.Claims"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void InsureeEntity_Claims_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var insuree = new InsureeEntity();

        // Assert
        insuree.Claims.Should().NotBeNull().And.BeEmpty();
    }

    /// <summary>
    /// Verifies that <see cref="InsureeEntity.MedicalHistories"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void InsureeEntity_MedicalHistories_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var insuree = new InsureeEntity();

        // Assert
        insuree.MedicalHistories.Should().NotBeNull().And.BeEmpty();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // CustomerPolicyEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="CustomerPolicyEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void CustomerPolicyEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var policy = new CustomerPolicyEntity();

        // Assert
        policy.PolicyNumber.Should().BeEmpty();
        policy.InsureeNumber.Should().BeEmpty();
        policy.PolicyPlanId.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="CustomerPolicyEntity"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void CustomerPolicyEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var start   = new DateTime(2023, 1, 1);
        var end     = new DateTime(2024, 1, 1);
        var waiting = new DateTime(2023, 4, 1);

        // Act
        var policy = new CustomerPolicyEntity
        {
            PolicyNumber           = "POL-100",
            InsureeNumber          = "INS-001",
            PolicyPlanId           = "PLAN-GOLD",
            PolicyStartDate        = start,
            PolicyEndDate          = end,
            WaitingPeriodEndDate   = waiting,
            PremiumAmount          = 12_000m,
            PremiumStatus          = MedicalInsurance.Domain.Enums.PremiumStatus.Paid,
            CoverageAmount         = 500_000m,
            RemainingCoverageAmount = 450_000m,
            PolicyStatus           = PolicyStatus.Active
        };

        // Assert
        policy.PolicyNumber.Should().Be("POL-100");
        policy.InsureeNumber.Should().Be("INS-001");
        policy.PolicyPlanId.Should().Be("PLAN-GOLD");
        policy.PolicyStartDate.Should().Be(start);
        policy.PolicyEndDate.Should().Be(end);
        policy.WaitingPeriodEndDate.Should().Be(waiting);
        policy.PremiumAmount.Should().Be(12_000m);
        policy.PremiumStatus.Should().Be(MedicalInsurance.Domain.Enums.PremiumStatus.Paid);
        policy.CoverageAmount.Should().Be(500_000m);
        policy.RemainingCoverageAmount.Should().Be(450_000m);
        policy.PolicyStatus.Should().Be(PolicyStatus.Active);
    }

    /// <summary>
    /// Verifies that <see cref="CustomerPolicyEntity.Claims"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void CustomerPolicyEntity_Claims_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var policy = new CustomerPolicyEntity();

        // Assert
        policy.Claims.Should().NotBeNull().And.BeEmpty();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // ClaimDocument
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="ClaimDocument"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void ClaimDocument_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var doc = new ClaimDocument();

        // Assert
        doc.ClaimNumber.Should().BeEmpty();
        doc.FileName.Should().BeEmpty();
        doc.FilePath.Should().BeEmpty();
        doc.OriginalFileName.Should().BeEmpty();
        doc.ContentType.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="ClaimDocument"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void ClaimDocument_PropertySetters_RetainValues()
    {
        // Arrange
        var uploaded = new DateTime(2024, 3, 20);

        // Act
        var doc = new ClaimDocument
        {
            ClaimDocumentId  = 1,
            ClaimNumber      = "CLM-001",
            DocumentType     = DocumentType.HospitalBill,
            FileName         = "bill_20240320.pdf",
            FilePath         = "/uploads/claims/CLM-001/bill_20240320.pdf",
            OriginalFileName = "Hospital_Bill.pdf",
            ContentType      = "application/pdf",
            FileSize         = 204_800L,
            UploadedDate     = uploaded,
            IsVerified       = true
        };

        // Assert
        doc.ClaimDocumentId.Should().Be(1);
        doc.ClaimNumber.Should().Be("CLM-001");
        doc.DocumentType.Should().Be(DocumentType.HospitalBill);
        doc.FileName.Should().Be("bill_20240320.pdf");
        doc.FilePath.Should().Be("/uploads/claims/CLM-001/bill_20240320.pdf");
        doc.OriginalFileName.Should().Be("Hospital_Bill.pdf");
        doc.ContentType.Should().Be("application/pdf");
        doc.FileSize.Should().Be(204_800L);
        doc.UploadedDate.Should().Be(uploaded);
        doc.IsVerified.Should().BeTrue();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimDocument.DocumentVerifications"/> is initialized
    /// to a non-null, empty collection upon construction.
    /// </summary>
    [Fact]
    public void ClaimDocument_DocumentVerifications_InitializedToEmptyCollection()
    {
        // Arrange & Act
        var doc = new ClaimDocument();

        // Assert
        doc.DocumentVerifications.Should().NotBeNull().And.BeEmpty();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // SettlementEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="SettlementEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void SettlementEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var settlement = new SettlementEntity();

        // Assert
        settlement.SettlementNumber.Should().BeEmpty();
        settlement.ClaimNumber.Should().BeEmpty();
        settlement.PolicyNumber.Should().BeEmpty();
        settlement.TransactionReference.Should().BeEmpty();
        settlement.Remarks.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="SettlementEntity"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void SettlementEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var settledOn = new DateTime(2024, 6, 1);

        // Act
        var settlement = new SettlementEntity
        {
            SettlementId         = 10,
            SettlementNumber     = "SETT-001",
            ClaimNumber          = "CLM-001",
            PolicyNumber         = "POL-100",
            SettlementAmount     = 48_000m,
            SettlementDate       = settledOn,
            SettlementStatus     = SettlementStatus.Processed,
            TransactionReference = "TXN-ABC123",
            Remarks              = "Fully settled"
        };

        // Assert
        settlement.SettlementId.Should().Be(10);
        settlement.SettlementNumber.Should().Be("SETT-001");
        settlement.ClaimNumber.Should().Be("CLM-001");
        settlement.PolicyNumber.Should().Be("POL-100");
        settlement.SettlementAmount.Should().Be(48_000m);
        settlement.SettlementDate.Should().Be(settledOn);
        settlement.SettlementStatus.Should().Be(SettlementStatus.Processed);
        settlement.TransactionReference.Should().Be("TXN-ABC123");
        settlement.Remarks.Should().Be("Fully settled");
    }

    // ─────────────────────────────────────────────────────────────────────────
    // ClaimReviewEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="ClaimReviewEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void ClaimReviewEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var review = new ClaimReviewEntity();

        // Assert
        review.ClaimNumber.Should().BeEmpty();
        review.ReviewerUserId.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="ClaimReviewEntity"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void ClaimReviewEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var reviewDate   = new DateTime(2024, 4, 10);
        var createdDate  = new DateTime(2024, 4, 9);
        var updatedDate  = new DateTime(2024, 4, 11);

        // Act
        var review = new ClaimReviewEntity
        {
            ClaimReviewId  = 5,
            ClaimNumber    = "CLM-001",
            ReviewerUserId = "reviewer@insurer.com",
            ReviewDate     = reviewDate,
            ReviewStatus   = ClaimReviewStatus.RecommendedForApproval,
            Decision       = ClaimDecision.Approve,
            ApprovedAmount = 45_000m,
            ReviewRemarks  = "All documents verified",
            CreatedDate    = createdDate,
            UpdatedDate    = updatedDate
        };

        // Assert
        review.ClaimReviewId.Should().Be(5);
        review.ClaimNumber.Should().Be("CLM-001");
        review.ReviewerUserId.Should().Be("reviewer@insurer.com");
        review.ReviewDate.Should().Be(reviewDate);
        review.ReviewStatus.Should().Be(ClaimReviewStatus.RecommendedForApproval);
        review.Decision.Should().Be(ClaimDecision.Approve);
        review.ApprovedAmount.Should().Be(45_000m);
        review.ReviewRemarks.Should().Be("All documents verified");
        review.CreatedDate.Should().Be(createdDate);
        review.UpdatedDate.Should().Be(updatedDate);
    }

    /// <summary>
    /// Verifies that <see cref="ClaimReviewEntity.ReviewRemarks"/> accepts <c>null</c>.
    /// </summary>
    [Fact]
    public void ClaimReviewEntity_ReviewRemarks_AcceptsNull()
    {
        // Arrange & Act
        var review = new ClaimReviewEntity { ReviewRemarks = null };

        // Assert
        review.ReviewRemarks.Should().BeNull();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // ClaimQueryEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="ClaimQueryEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void ClaimQueryEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var query = new ClaimQueryEntity();

        // Assert
        query.ClaimNumber.Should().BeEmpty();
        query.QueryText.Should().BeEmpty();
        query.Status.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="ClaimQueryEntity"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void ClaimQueryEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var raised    = new DateTime(2024, 4, 12);
        var responded = new DateTime(2024, 4, 14);

        // Act
        var query = new ClaimQueryEntity
        {
            ClaimQueryId   = 3,
            ClaimNumber    = "CLM-001",
            QueryText      = "Please provide discharge summary.",
            ResponseText   = "Document attached.",
            QueryRaisedDate = raised,
            ResponseDate   = responded,
            Status         = "Responded"
        };

        // Assert
        query.ClaimQueryId.Should().Be(3);
        query.ClaimNumber.Should().Be("CLM-001");
        query.QueryText.Should().Be("Please provide discharge summary.");
        query.ResponseText.Should().Be("Document attached.");
        query.QueryRaisedDate.Should().Be(raised);
        query.ResponseDate.Should().Be(responded);
        query.Status.Should().Be("Responded");
    }

    /// <summary>
    /// Verifies that <see cref="ClaimQueryEntity.ResponseText"/> accepts <c>null</c>.
    /// </summary>
    [Fact]
    public void ClaimQueryEntity_ResponseText_AcceptsNull()
    {
        // Arrange & Act
        var query = new ClaimQueryEntity { ResponseText = null };

        // Assert
        query.ResponseText.Should().BeNull();
    }

    /// <summary>
    /// Verifies that <see cref="ClaimQueryEntity.ResponseDate"/> accepts <c>null</c>.
    /// </summary>
    [Fact]
    public void ClaimQueryEntity_ResponseDate_AcceptsNull()
    {
        // Arrange & Act
        var query = new ClaimQueryEntity { ResponseDate = null };

        // Assert
        query.ResponseDate.Should().BeNull();
    }

    // ─────────────────────────────────────────────────────────────────────────
    // MedicalHistoryEntity
    // ─────────────────────────────────────────────────────────────────────────

    /// <summary>
    /// Verifies that string properties on <see cref="MedicalHistoryEntity"/>
    /// default to <see cref="string.Empty"/> upon construction.
    /// </summary>
    [Fact]
    public void MedicalHistoryEntity_StringProperties_DefaultToEmpty()
    {
        // Arrange & Act
        var history = new MedicalHistoryEntity();

        // Assert
        history.InsureeNumber.Should().BeEmpty();
        history.DiseaseName.Should().BeEmpty();
    }

    /// <summary>
    /// Verifies that all scalar properties on <see cref="MedicalHistoryEntity"/>
    /// can be set and that the values are retained correctly.
    /// </summary>
    [Fact]
    public void MedicalHistoryEntity_PropertySetters_RetainValues()
    {
        // Arrange
        var diagDate  = new DateTime(2020, 3, 5);
        var surgDate  = new DateTime(2021, 7, 22);

        // Act
        var history = new MedicalHistoryEntity
        {
            MedicalHistoryId    = 1,
            InsureeNumber       = "INS-001",
            DiagnosisType       = DiagnosisType.Diabetes,
            DiseaseName         = "Type 2 Diabetes",
            DiagnosisDate       = diagDate,
            IsChronicDisease    = true,
            IsUnderMedication   = true,
            MedicationDetails   = "Metformin 500mg",
            IsSurgeryPerformed  = true,
            SurgeryDetails      = "Appendectomy",
            SurgeryDate         = surgDate,
            Allergies           = "Penicillin",
            FamilyMedicalHistory = "Father: Hypertension",
            DoctorRemarks       = "Well-controlled"
        };

        // Assert
        history.MedicalHistoryId.Should().Be(1);
        history.InsureeNumber.Should().Be("INS-001");
        history.DiagnosisType.Should().Be(DiagnosisType.Diabetes);
        history.DiseaseName.Should().Be("Type 2 Diabetes");
        history.DiagnosisDate.Should().Be(diagDate);
        history.IsChronicDisease.Should().BeTrue();
        history.IsUnderMedication.Should().BeTrue();
        history.MedicationDetails.Should().Be("Metformin 500mg");
        history.IsSurgeryPerformed.Should().BeTrue();
        history.SurgeryDetails.Should().Be("Appendectomy");
        history.SurgeryDate.Should().Be(surgDate);
        history.Allergies.Should().Be("Penicillin");
        history.FamilyMedicalHistory.Should().Be("Father: Hypertension");
        history.DoctorRemarks.Should().Be("Well-controlled");
    }

    /// <summary>
    /// Verifies that nullable string properties on <see cref="MedicalHistoryEntity"/>
    /// accept <c>null</c> values.
    /// </summary>
    [Fact]
    public void MedicalHistoryEntity_NullableProperties_AcceptNull()
    {
        // Arrange & Act
        var history = new MedicalHistoryEntity
        {
            MedicationDetails    = null,
            SurgeryDetails       = null,
            SurgeryDate          = null,
            Allergies            = null,
            FamilyMedicalHistory = null,
            DoctorRemarks        = null,
            Insuree              = null
        };

        // Assert
        history.MedicationDetails.Should().BeNull();
        history.SurgeryDetails.Should().BeNull();
        history.SurgeryDate.Should().BeNull();
        history.Allergies.Should().BeNull();
        history.FamilyMedicalHistory.Should().BeNull();
        history.DoctorRemarks.Should().BeNull();
        history.Insuree.Should().BeNull();
    }
}
