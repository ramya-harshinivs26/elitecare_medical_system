using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MedicalInsurance.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedMedicalHistoryTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MedicalHistories",
                columns: table => new
                {
                    MedicalHistoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InsureeNumber = table.Column<string>(type: "nvarchar(20)", nullable: false),
                    DiagnosisType = table.Column<int>(type: "int", nullable: false),
                    DiseaseName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DiagnosisDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsChronicDisease = table.Column<bool>(type: "bit", nullable: false),
                    IsUnderMedication = table.Column<bool>(type: "bit", nullable: false),
                    MedicationDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsSurgeryPerformed = table.Column<bool>(type: "bit", nullable: false),
                    SurgeryDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SurgeryDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Allergies = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FamilyMedicalHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DoctorRemarks = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InsureeEntityInsureeNumber = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ModifiedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MedicalHistories", x => x.MedicalHistoryId);
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Insurees_InsureeEntityInsureeNumber",
                        column: x => x.InsureeEntityInsureeNumber,
                        principalTable: "Insurees",
                        principalColumn: "InsureeNumber");
                    table.ForeignKey(
                        name: "FK_MedicalHistories_Insurees_InsureeNumber",
                        column: x => x.InsureeNumber,
                        principalTable: "Insurees",
                        principalColumn: "InsureeNumber",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_InsureeEntityInsureeNumber",
                table: "MedicalHistories",
                column: "InsureeEntityInsureeNumber");

            migrationBuilder.CreateIndex(
                name: "IX_MedicalHistories_InsureeNumber",
                table: "MedicalHistories",
                column: "InsureeNumber");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MedicalHistories");
        }
    }
}
