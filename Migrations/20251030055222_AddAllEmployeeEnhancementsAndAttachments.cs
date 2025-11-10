using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspnetCoreMvcFull.Migrations
{
    /// <inheritdoc />
    public partial class AddAllEmployeeEnhancementsAndAttachments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CreditorsDeduction",
                table: "SalaryDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PreviousPeriodInstallment",
                table: "SalaryDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "ReplacementInstallment",
                table: "SalaryDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "RevenueDeduction",
                table: "SalaryDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "UnpaidLeaveInstallment",
                table: "SalaryDetails",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Achievements",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AppreciationNotes",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LastPerformanceReport",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousJobs",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SocialInsuranceNumber",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TrainingCourses",
                table: "Employees",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "EmployeeAttachment",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EmployeeId = table.Column<int>(type: "int", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StoredFileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UploadDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EmployeeAttachment_Employees_EmployeeId",
                        column: x => x.EmployeeId,
                        principalTable: "Employees",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeAttachment_EmployeeId",
                table: "EmployeeAttachment",
                column: "EmployeeId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EmployeeAttachment");

            migrationBuilder.DropColumn(
                name: "CreditorsDeduction",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "PreviousPeriodInstallment",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "ReplacementInstallment",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "RevenueDeduction",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "UnpaidLeaveInstallment",
                table: "SalaryDetails");

            migrationBuilder.DropColumn(
                name: "Achievements",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "AppreciationNotes",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LastPerformanceReport",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PreviousJobs",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "SocialInsuranceNumber",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "TrainingCourses",
                table: "Employees");
        }
    }
}
