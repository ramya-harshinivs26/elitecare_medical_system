using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Insurees",
                columns: table => new
                {
                    InsureeNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Gender = table.Column<int>(type: "int", nullable: false),
                    BloodGroup = table.Column<int>(type: "int", nullable: false),
                    MaritalStatus = table.Column<int>(type: "int", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AlternatePhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AddressLine2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    City = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    State = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PostalCode = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Country = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IdentityProofType = table.Column<int>(type: "int", nullable: false),
                    IdentityProofNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EmergencyContactName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EmergencyContactRelationship = table.Column<int>(type: "int", nullable: false),
                    EmergencyContactPhone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Insurees", x => x.InsureeNumber);
                });

            migrationBuilder.CreateTable(
                name: "PolicyCategories",
                columns: table => new
                {
                    PolicyCategoryId = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyCategories", x => x.PolicyCategoryId);
                });

            migrationBuilder.CreateTable(
                name: "PolicySubCategories",
                columns: table => new
                {
                    PolicySubCategoryId = table.Column<string>(type: "nvarchar(25)", maxLength: 25, nullable: false),
                    PolicyCategoryId = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    SubCategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicySubCategories", x => x.PolicySubCategoryId);
                    table.ForeignKey(
                        name: "FK_PolicySubCategories_PolicyCategories_PolicyCategoryId",
                        column: x => x.PolicyCategoryId,
                        principalTable: "PolicyCategories",
                        principalColumn: "PolicyCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PolicyPlans",
                columns: table => new
                {
                    PolicyPlanId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PolicyCategoryId = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    PolicySubCategoryId = table.Column<string>(type: "nvarchar(25)", nullable: false),
                    PlanName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PremiumAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    WaitingPeriodMonths = table.Column<int>(type: "int", nullable: false),
                    RoomRentLimitPerDay = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsCashlessAvailable = table.Column<bool>(type: "bit", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyPlans", x => x.PolicyPlanId);
                    table.ForeignKey(
                        name: "FK_PolicyPlans_PolicyCategories_PolicyCategoryId",
                        column: x => x.PolicyCategoryId,
                        principalTable: "PolicyCategories",
                        principalColumn: "PolicyCategoryId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_PolicyPlans_PolicySubCategories_PolicySubCategoryId",
                        column: x => x.PolicySubCategoryId,
                        principalTable: "PolicySubCategories",
                        principalColumn: "PolicySubCategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerPolicies",
                columns: table => new
                {
                    PolicyNumber = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    InsureeNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    PolicyPlanId = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    PolicyStartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PolicyEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    WaitingPeriodEndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PremiumAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsPremiumPaid = table.Column<bool>(type: "bit", nullable: false),
                    CoverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RemainingCoverageAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PolicyStatus = table.Column<int>(type: "int", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerPolicies", x => x.PolicyNumber);
                    table.ForeignKey(
                        name: "FK_CustomerPolicies_Insurees_InsureeNumber",
                        column: x => x.InsureeNumber,
                        principalTable: "Insurees",
                        principalColumn: "InsureeNumber",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerPolicies_PolicyPlans_PolicyPlanId",
                        column: x => x.PolicyPlanId,
                        principalTable: "PolicyPlans",
                        principalColumn: "PolicyPlanId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPolicies_InsureeNumber",
                table: "CustomerPolicies",
                column: "InsureeNumber");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerPolicies_PolicyPlanId",
                table: "CustomerPolicies",
                column: "PolicyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PolicyCategories_CategoryName",
                table: "PolicyCategories",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PolicyPlans_PolicyCategoryId",
                table: "PolicyPlans",
                column: "PolicyCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PolicyPlans_PolicySubCategoryId",
                table: "PolicyPlans",
                column: "PolicySubCategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_PolicySubCategories_PolicyCategoryId",
                table: "PolicySubCategories",
                column: "PolicyCategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerPolicies");

            migrationBuilder.DropTable(
                name: "Insurees");

            migrationBuilder.DropTable(
                name: "PolicyPlans");

            migrationBuilder.DropTable(
                name: "PolicySubCategories");

            migrationBuilder.DropTable(
                name: "PolicyCategories");
        }
    }
}
