using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPolicyManagementModule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsPremiumPaid",
                table: "CustomerPolicies");

            migrationBuilder.AlterColumn<string>(
                name: "PlanName",
                table: "PolicyPlans",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "PolicyPlans",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<int>(
                name: "MaximumEligibleAge",
                table: "PolicyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "MinimumEligibleAge",
                table: "PolicyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "PlanCode",
                table: "PolicyPlans",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "PolicyDurationMonths",
                table: "PolicyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VersionNumber",
                table: "PolicyPlans",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PremiumStatus",
                table: "CustomerPolicies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "PolicyBenefits",
                columns: table => new
                {
                    PolicyBenefitId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PolicyPlanId = table.Column<string>(type: "nvarchar(30)", nullable: false),
                    BenefitName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyBenefits", x => x.PolicyBenefitId);
                    table.ForeignKey(
                        name: "FK_PolicyBenefits_PolicyPlans_PolicyPlanId",
                        column: x => x.PolicyPlanId,
                        principalTable: "PolicyPlans",
                        principalColumn: "PolicyPlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PolicyExclusions",
                columns: table => new
                {
                    PolicyExclusionId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    PolicyPlanId = table.Column<string>(type: "nvarchar(30)", nullable: false),
                    ExclusionName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PolicyExclusions", x => x.PolicyExclusionId);
                    table.ForeignKey(
                        name: "FK_PolicyExclusions_PolicyPlans_PolicyPlanId",
                        column: x => x.PolicyPlanId,
                        principalTable: "PolicyPlans",
                        principalColumn: "PolicyPlanId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "PolicyBenefits",
                columns: new[] { "PolicyBenefitId", "BenefitName", "CreatedDate", "Description", "IsActive", "ModifiedDate", "PolicyPlanId", "UpdatedDate" },
                values: new object[,]
                {
                    { "BEN-01", "Hospitalization Coverage", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Covers room rent, nursing, boarding expenses.", true, null, "PLN-IND-BAS-SIL-001", null },
                    { "BEN-02", "Ambulance Charges", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Coverage up to ₹2,000 per hospitalization.", true, null, "PLN-IND-BAS-SIL-001", null },
                    { "BEN-03", "Hospitalization Coverage", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Covers room rent, nursing, boarding expenses.", true, null, "PLN-IND-BAS-GOL-001", null },
                    { "BEN-04", "Ambulance Charges", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Coverage up to ₹5,000 per hospitalization.", true, null, "PLN-IND-BAS-GOL-001", null },
                    { "BEN-05", "Day Care Procedures", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Covers day care procedures requiring less than 24 hours hospitalization.", true, null, "PLN-IND-BAS-GOL-001", null },
                    { "BEN-06", "Comprehensive Hospitalization", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "No limit on room rent or nursing.", true, null, "PLN-IND-BAS-PLA-001", null },
                    { "BEN-07", "Ambulance Charges", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Actuals covered.", true, null, "PLN-IND-BAS-PLA-001", null },
                    { "BEN-08", "Pre and Post Hospitalization", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "60 days pre and 90 days post covered.", true, null, "PLN-IND-BAS-PLA-001", null }
                });

            migrationBuilder.InsertData(
                table: "PolicyExclusions",
                columns: new[] { "PolicyExclusionId", "CreatedDate", "Description", "ExclusionName", "IsActive", "ModifiedDate", "PolicyPlanId", "UpdatedDate" },
                values: new object[,]
                {
                    { "EXC-01", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unless required due to an accident.", "Cosmetic Surgery", true, null, "PLN-IND-BAS-SIL-001", null },
                    { "EXC-02", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unproven or experimental treatments are not covered.", "Experimental Treatment", true, null, "PLN-IND-BAS-SIL-001", null },
                    { "EXC-03", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Unless required due to an accident.", "Cosmetic Surgery", true, null, "PLN-IND-BAS-GOL-001", null },
                    { "EXC-04", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Intentional self-injury or suicide attempt.", "Self-Inflicted Injury", true, null, "PLN-IND-BAS-PLA-001", null }
                });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-GOL-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 60, 18, "GRP-GOL-01", 12, 1 });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-PLA-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 60, 18, "GRP-PLA-01", 12, 1 });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-SIL-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 60, 18, "GRP-SIL-01", 12, 1 });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-GOL-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 65, 18, "IND-GOL-01", 12, 1 });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-PLA-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 65, 18, "IND-PLA-01", 12, 1 });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-SIL-001",
                columns: new[] { "MaximumEligibleAge", "MinimumEligibleAge", "PlanCode", "PolicyDurationMonths", "VersionNumber" },
                values: new object[] { 65, 18, "IND-SIL-01", 12, 1 });

            migrationBuilder.CreateIndex(
                name: "IX_PolicyBenefits_PolicyPlanId",
                table: "PolicyBenefits",
                column: "PolicyPlanId");

            migrationBuilder.CreateIndex(
                name: "IX_PolicyExclusions_PolicyPlanId",
                table: "PolicyExclusions",
                column: "PolicyPlanId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PolicyBenefits");

            migrationBuilder.DropTable(
                name: "PolicyExclusions");

            migrationBuilder.DropColumn(
                name: "MaximumEligibleAge",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "MinimumEligibleAge",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "PlanCode",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "PolicyDurationMonths",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "VersionNumber",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "PremiumStatus",
                table: "CustomerPolicies");

            migrationBuilder.AlterColumn<string>(
                name: "PlanName",
                table: "PolicyPlans",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "PolicyPlans",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);

            migrationBuilder.AddColumn<bool>(
                name: "IsPremiumPaid",
                table: "CustomerPolicies",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
