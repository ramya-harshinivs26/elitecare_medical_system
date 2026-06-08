using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ClaimDocumentFileStorage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DocumentName",
                table: "ClaimDocuments");

            migrationBuilder.RenameColumn(
                name: "DocumentPath",
                table: "ClaimDocuments",
                newName: "FilePath");

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "PolicySubCategories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "PolicyPlans",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "PolicyCategories",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "Insurees",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "CustomerPolicies",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ContentType",
                table: "ClaimDocuments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FileName",
                table: "ClaimDocuments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<long>(
                name: "FileSize",
                table: "ClaimDocuments",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTime>(
                name: "ModifiedDate",
                table: "ClaimDocuments",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OriginalFileName",
                table: "ClaimDocuments",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-CRI-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-FAM-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-GRP-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-IND-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-MAT-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyCategories",
                keyColumn: "PolicyCategoryId",
                keyValue: "CAT-PAC-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-GOL-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-PLA-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-GRP-COR-SIL-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-GOL-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-PLA-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicyPlans",
                keyColumn: "PolicyPlanId",
                keyValue: "PLN-IND-BAS-SIL-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-GRP-COR-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-IND-BAS-001",
                column: "ModifiedDate",
                value: null);

            migrationBuilder.UpdateData(
                table: "PolicySubCategories",
                keyColumn: "PolicySubCategoryId",
                keyValue: "SUB-IND-COM-001",
                column: "ModifiedDate",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "PolicySubCategories");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "PolicyPlans");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "PolicyCategories");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "Insurees");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "CustomerPolicies");

            migrationBuilder.DropColumn(
                name: "ContentType",
                table: "ClaimDocuments");

            migrationBuilder.DropColumn(
                name: "FileName",
                table: "ClaimDocuments");

            migrationBuilder.DropColumn(
                name: "FileSize",
                table: "ClaimDocuments");

            migrationBuilder.DropColumn(
                name: "ModifiedDate",
                table: "ClaimDocuments");

            migrationBuilder.DropColumn(
                name: "OriginalFileName",
                table: "ClaimDocuments");

            migrationBuilder.RenameColumn(
                name: "FilePath",
                table: "ClaimDocuments",
                newName: "DocumentPath");

            migrationBuilder.AddColumn<string>(
                name: "DocumentName",
                table: "ClaimDocuments",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");
        }
    }
}
