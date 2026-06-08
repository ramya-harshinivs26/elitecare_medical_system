using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "PolicyCategories",
                columns: new[] { "PolicyCategoryId", "CategoryName", "CreatedDate", "Description", "IsActive", "UpdatedDate" },
                values: new object[,]
                {
                    { "CAT-CRI-001", "Critical Illness", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Critical illness coverage", true, null },
                    { "CAT-FAM-001", "Family Floater", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Family floater insurance", true, null },
                    { "CAT-GRP-001", "Group Health", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate group health insurance", true, null },
                    { "CAT-IND-001", "Individual Health", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Individual health insurance", true, null },
                    { "CAT-MAT-001", "Maternity", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Maternity insurance", true, null },
                    { "CAT-PAC-001", "Personal Accident", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Personal accident insurance", true, null }
                });

            migrationBuilder.InsertData(
                table: "PolicySubCategories",
                columns: new[] { "PolicySubCategoryId", "CreatedDate", "Description", "IsActive", "PolicyCategoryId", "SubCategoryName", "UpdatedDate" },
                values: new object[,]
                {
                    { "SUB-GRP-COR-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate employee plan", true, "CAT-GRP-001", "Corporate Employee", null },
                    { "SUB-IND-BAS-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Basic individual plan", true, "CAT-IND-001", "Basic Individual", null },
                    { "SUB-IND-COM-001", new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Comprehensive individual plan", true, "CAT-IND-001", "Comprehensive Individual", null }
                });

            migrationBuilder.InsertData(
                table: "PolicyPlans",
                columns: new[] { "PolicyPlanId", "CoverageAmount", "CreatedDate", "Description", "IsActive", "IsCashlessAvailable", "PlanName", "PolicyCategoryId", "PolicySubCategoryId", "PremiumAmount", "RoomRentLimitPerDay", "UpdatedDate", "WaitingPeriodMonths" },
                values: new object[,]
                {
                    { "PLN-GRP-COR-GOL-001", 750000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate Gold Plan", true, true, "Gold", "CAT-GRP-001", "SUB-GRP-COR-001", 7000m, 7000m, null, 6 },
                    { "PLN-GRP-COR-PLA-001", 1500000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate Platinum Plan", true, true, "Platinum", "CAT-GRP-001", "SUB-GRP-COR-001", 12000m, 999999m, null, 3 },
                    { "PLN-GRP-COR-SIL-001", 500000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Corporate Silver Plan", true, true, "Silver", "CAT-GRP-001", "SUB-GRP-COR-001", 4500m, 3000m, null, 6 },
                    { "PLN-IND-BAS-GOL-001", 500000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Gold individual plan", true, true, "Gold", "CAT-IND-001", "SUB-IND-BAS-001", 8500m, 7000m, null, 12 },
                    { "PLN-IND-BAS-PLA-001", 1000000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Platinum individual plan", true, true, "Platinum", "CAT-IND-001", "SUB-IND-BAS-001", 15000m, 999999m, null, 6 },
                    { "PLN-IND-BAS-SIL-001", 300000m, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Silver individual plan", true, true, "Silver", "CAT-IND-001", "SUB-IND-BAS-001", 5000m, 3000m, null, 12 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-CRI-001");

            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-FAM-001");

            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-MAT-001");

            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-PAC-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-GOL-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-PLA-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-SIL-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-GOL-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-PLA-001");

            migrationBuilder.DeleteData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-SIL-001");

            migrationBuilder.DeleteData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-IND-COM-001");

            migrationBuilder.DeleteData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-GRP-COR-001");

            migrationBuilder.DeleteData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-IND-BAS-001");

            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-GRP-001");

            migrationBuilder.DeleteData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-IND-001");
        }
    }
}
