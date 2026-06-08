using FluentAssertions;
using MedicalInsurance.Application.DTO;
using MedicalInsurance.Application.Interfaces;
using MedicalInsurance.Application.Interfaces.Repositories;
using MedicalInsurance.Application.Services;
using MedicalInsurance.Domain.Entities;
using MedicalInsurance.Domain.Enums;
using MedicalInsuranceClaim.Domain.Enums;
using Moq;

namespace MedicalInsurance.Tests.Validators
{
    /// <summary>
    /// Unit tests for <see cref="ClaimValidationService.ValidateClaimCreationAsync"/>.
    /// Covers every guard clause and the happy-path scenario to achieve 100 % branch coverage.
    /// </summary>
    public class ClaimValidationServiceTests
    {
        // ------------------------------------------------------------------ //
        // Infrastructure                                                       //
        // ------------------------------------------------------------------ //

        private readonly Mock<IPolicyRepository>  _policyRepoMock;
        private readonly Mock<IInsureeRepository> _insureeRepoMock;
        private readonly Mock<IClaimRepository>   _claimRepoMock;
        private readonly ClaimValidationService   _sut;

        /// <summary>
        /// Initialises mocks and creates the system under test.
        /// </summary>
        public ClaimValidationServiceTests()
        {
            _policyRepoMock  = new Mock<IPolicyRepository>();
            _insureeRepoMock = new Mock<IInsureeRepository>();
            _claimRepoMock   = new Mock<IClaimRepository>();

            _sut = new ClaimValidationService(
                _policyRepoMock.Object,
                _insureeRepoMock.Object,
                _claimRepoMock.Object);
        }

        // ------------------------------------------------------------------ //
        // Helpers                                                              //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// Builds a fully valid <see cref="CreateClaimDTO"/> so individual tests
        /// need only override the property relevant to their scenario.
        /// </summary>
        private static CreateClaimDTO BuildValidRequest() => new CreateClaimDTO
        {
            PolicyNumber              = "POL-001",
            InsureeNumber             = "INS-001",
            HospitalName              = "City Hospital",
            HospitalCode = "HOSP-REG-001",
            AdmissionDate             = new DateTime(2026, 1, 10),
            DischargeDate             = new DateTime(2026, 1, 15),
            Diagnosis                 = "Appendicitis",
            TreatmentDescription      = "Appendectomy",
            ClaimAmount               = 5_000m,
            Remarks                   = string.Empty
        };

        /// <summary>
        /// Builds a <see cref="CustomerPolicyEntity"/> that passes every policy-level check.
        /// </summary>
        private static CustomerPolicyEntity BuildActivePolicy(string policyNumber = "POL-001") =>
            new CustomerPolicyEntity
            {
                PolicyNumber           = policyNumber,
                PolicyStatus           = PolicyStatus.Active,
                PremiumStatus          = PremiumStatus.Paid,
                WaitingPeriodEndDate   = DateTime.UtcNow.AddMonths(-3),   // well in the past
                RemainingCoverageAmount = 50_000m,
                IsActive               = true
            };

        /// <summary>
        /// Builds an <see cref="InsureeEntity"/> that passes every insuree-level check.
        /// </summary>
        private static InsureeEntity BuildActiveInsuree(string insureeNumber = "INS-001") =>
            new InsureeEntity
            {
                InsureeNumber = insureeNumber,
                FirstName     = "Jane",
                LastName      = "Doe",
                IsActive      = true
            };

        /// <summary>
        /// Configures the policy repository mock to return <paramref name="policy"/>
        /// for any policy number.
        /// </summary>
        private void SetupPolicyRepo(CustomerPolicyEntity? policy) =>
            _policyRepoMock
                .Setup(r => r.GetByPolicyNumberAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(policy);

        /// <summary>
        /// Configures the insuree repository mock to return <paramref name="insuree"/>
        /// for any insuree number.
        /// </summary>
        private void SetupInsureeRepo(InsureeEntity? insuree) =>
            _insureeRepoMock
                .Setup(r => r.GetByInsureeNumberAsync(It.IsAny<string>()))
                .ReturnsAsync(insuree);

        /// <summary>
        /// Configures the claim repository mock to return <paramref name="existingClaims"/>
        /// for any policy number.
        /// </summary>
        private void SetupClaimRepo(IReadOnlyList<ClaimEntity> existingClaims) =>
            _claimRepoMock
                .Setup(r => r.GetByPolicyNumberAsync(
                    It.IsAny<string>(),
                    It.IsAny<CancellationToken>()))
                .ReturnsAsync(existingClaims);

        // ------------------------------------------------------------------ //
        // Tests – Policy guard clauses                                         //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// When the policy is not found in the repository, the service must throw
        /// an <see cref="Exception"/> whose message indicates the policy does not exist.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenPolicyNotFound_ThrowsException()
        {
            // Arrange
            SetupPolicyRepo(null);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Policy does not exist*");
        }

        /// <summary>
        /// When the policy exists but its status is not <see cref="PolicyStatus.Active"/>,
        /// the service must throw an <see cref="Exception"/> stating the policy is inactive.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenPolicyInactive_ThrowsException()
        {
            // Arrange
            var policy = BuildActivePolicy();
            policy.PolicyStatus = PolicyStatus.Expired;          // make it inactive
            SetupPolicyRepo(policy);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Policy is inactive*");
        }

        /// <summary>
        /// When the premium has not been paid, the service must throw an
        /// <see cref="Exception"/> about premium payment being pending.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenPremiumNotPaid_ThrowsException()
        {
            // Arrange
            var policy = BuildActivePolicy();
            policy.PremiumStatus = MedicalInsurance.Domain.Enums.PremiumStatus.Pending;
            SetupPolicyRepo(policy);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Premium payment pending*");
        }

        /// <summary>
        /// When the waiting period end date is in the future, the service must throw
        /// an <see cref="Exception"/> stating the waiting period has not been completed.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenWaitingPeriodNotCompleted_ThrowsException()
        {
            // Arrange
            var policy = BuildActivePolicy();
            policy.WaitingPeriodEndDate = DateTime.UtcNow.AddMonths(6);   // future date
            SetupPolicyRepo(policy);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Waiting period not completed*");
        }

        /// <summary>
        /// When the requested claim amount exceeds the policy's remaining coverage,
        /// the service must throw an <see cref="Exception"/> about coverage being exceeded.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenClaimAmountExceedsRemainingCoverage_ThrowsException()
        {
            // Arrange
            var policy = BuildActivePolicy();
            policy.RemainingCoverageAmount = 1_000m;
            SetupPolicyRepo(policy);

            var request = BuildValidRequest();
            request.ClaimAmount = 50_000m;     // far exceeds the 1 000 remaining

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Coverage amount exceeded*");
        }

        // ------------------------------------------------------------------ //
        // Tests – Insuree guard clauses                                        //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// When the insuree number does not resolve to a known insuree,
        /// the service must throw an <see cref="Exception"/> indicating the insuree does not exist.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenInsureeNotFound_ThrowsException()
        {
            // Arrange
            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(null);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Insuree does not exist*");
        }

        /// <summary>
        /// When the insuree is found but is marked inactive, the service must throw
        /// an <see cref="Exception"/> stating the insuree is inactive.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenInsureeInactive_ThrowsException()
        {
            // Arrange
            var insuree = BuildActiveInsuree();
            insuree.IsActive = false;

            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(insuree);
            var request = BuildValidRequest();

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Insuree is inactive*");
        }

        // ------------------------------------------------------------------ //
        // Tests – Date and amount guard clauses                                //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// When the admission date is later than the discharge date,
        /// the service must throw an <see cref="Exception"/> about the invalid date range.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenAdmissionDateAfterDischargeDate_ThrowsException()
        {
            // Arrange
            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(BuildActiveInsuree());

            var request = BuildValidRequest();
            request.AdmissionDate = new DateTime(2026, 2, 20);
            request.DischargeDate = new DateTime(2026, 2, 10);   // before admission

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Admission date cannot be after discharge date*");
        }

        /// <summary>
        /// When the claim amount is zero or negative, the service must throw an
        /// <see cref="Exception"/> requiring a positive amount.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenClaimAmountIsZero_ThrowsException()
        {
            // Arrange
            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(BuildActiveInsuree());

            var request = BuildValidRequest();
            request.ClaimAmount = 0m;

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Claim amount must be greater than zero*");
        }

        // ------------------------------------------------------------------ //
        // Tests – Duplicate detection                                          //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// When an existing active (non-rejected, non-settled) claim with matching
        /// insuree number, hospital, diagnosis, and admission date already exists,
        /// the service must throw an <see cref="Exception"/> about a duplicate claim.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenDuplicateClaimDetected_ThrowsException()
        {
            // Arrange
            var request = BuildValidRequest();

            // Existing claim that matches the request on all duplicate-check fields
            var duplicate = new ClaimEntity
            {
                PolicyNumber              = request.PolicyNumber,
                InsureeNumber             = request.InsureeNumber,
                HospitalRegistrationNumber = request.HospitalCode,
                Diagnosis                 = request.Diagnosis,
                AdmissionDate             = request.AdmissionDate,
                ClaimStatus               = ClaimStatus.Submitted   // active status
            };

            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(BuildActiveInsuree());
            SetupClaimRepo(new List<ClaimEntity> { duplicate });

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().ThrowAsync<Exception>()
                .WithMessage("*Duplicate Claim*");
        }

        // ------------------------------------------------------------------ //
        // Tests – Happy path                                                   //
        // ------------------------------------------------------------------ //

        /// <summary>
        /// When all validations pass, the method must complete without throwing
        /// any exception.
        /// </summary>
        [Fact]
        public async Task ValidateClaimCreationAsync_WhenAllValidationsPass_CompletesWithoutThrowing()
        {
            // Arrange
            var request = BuildValidRequest();

            SetupPolicyRepo(BuildActivePolicy());
            SetupInsureeRepo(BuildActiveInsuree());
            SetupClaimRepo(new List<ClaimEntity>());   // no existing claims

            // Act
            Func<Task> act = async () =>
                await _sut.ValidateClaimCreationAsync(request, CancellationToken.None);

            // Assert
            await act.Should().NotThrowAsync();
        }
    }
}
