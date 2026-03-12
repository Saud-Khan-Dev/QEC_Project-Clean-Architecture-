using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class removed_facultyId1_from_assessment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Assessments_Faculties_FacultyId1",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_FacultyId1",
                table: "Assessments");

            migrationBuilder.DropIndex(
                name: "IX_Assessments_Id",
                table: "Assessments");

            migrationBuilder.DropColumn(
                name: "FacultyId1",
                table: "Assessments");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Assessments",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateOnly),
                oldType: "date",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<DateOnly>(
                name: "CreatedAt",
                table: "Assessments",
                type: "date",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "FacultyId1",
                table: "Assessments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_FacultyId1",
                table: "Assessments",
                column: "FacultyId1");

            migrationBuilder.CreateIndex(
                name: "IX_Assessments_Id",
                table: "Assessments",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Assessments_Faculties_FacultyId1",
                table: "Assessments",
                column: "FacultyId1",
                principalTable: "Faculties",
                principalColumn: "Id");
        }
    }
}
