using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCoPayAndDeductibleWithSeed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CoPayPercentage",
                table: "PolicyPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "DeductibleAmount",
                table: "PolicyPlans",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-GOL-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 5m, 1000m });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-PLA-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-SIL-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 10m, 2000m });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-GOL-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 5m, 1000m });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-PLA-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 0m, 0m });

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-SIL-001",
                columns: new[] { "CoPayPercentage", "DeductibleAmount" },
                values: new object[] { 10m, 2000m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CoPayPercentage",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "DeductibleAmount",
                table: "PolicyPlans");
        }
    }
}
