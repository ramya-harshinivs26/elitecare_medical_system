using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class IncreasePolicyPlanIdLength2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerPolicies_PolicyPlans_PolicyPlanId",
                table: "CustomerPolicies");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyBenefits_PolicyPlans_PolicyPlanId",
                table: "PolicyBenefits");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyExclusions_PolicyPlans_PolicyPlanId",
                table: "PolicyExclusions");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyPlans",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyExclusions",
                type: "nvarchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyBenefits",
                type: "nvarchar(50)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "CustomerPolicies",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerPolicies_PolicyPlans_PolicyPlanId",
                table: "CustomerPolicies",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyBenefits_PolicyPlans_PolicyPlanId",
                table: "PolicyBenefits",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyExclusions_PolicyPlans_PolicyPlanId",
                table: "PolicyExclusions",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerPolicies_PolicyPlans_PolicyPlanId",
                table: "CustomerPolicies");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyBenefits_PolicyPlans_PolicyPlanId",
                table: "PolicyBenefits");

            migrationBuilder.DropForeignKey(
                name: "FK_PolicyExclusions_PolicyPlans_PolicyPlanId",
                table: "PolicyExclusions");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyPlans",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyExclusions",
                type: "nvarchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "PolicyBenefits",
                type: "nvarchar(30)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)");

            migrationBuilder.AlterColumn<string>(
                name: "PolicyPlanId",
                table: "CustomerPolicies",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerPolicies_PolicyPlans_PolicyPlanId",
                table: "CustomerPolicies",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyBenefits_PolicyPlans_PolicyPlanId",
                table: "PolicyBenefits",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PolicyExclusions_PolicyPlans_PolicyPlanId",
                table: "PolicyExclusions",
                column: "PolicyPlanId",
                principalTable: "PolicyPlans",
                principalColumn: "PolicyPlanId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
