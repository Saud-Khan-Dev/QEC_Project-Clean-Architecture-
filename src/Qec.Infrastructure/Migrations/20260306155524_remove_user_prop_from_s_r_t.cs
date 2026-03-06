using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class remove_user_prop_from_s_r_t : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StudentRequestsForClassEnrollment_Users_UserId",
                table: "StudentRequestsForClassEnrollment");

            migrationBuilder.DropIndex(
                name: "IX_StudentRequestsForClassEnrollment_UserId",
                table: "StudentRequestsForClassEnrollment");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "StudentRequestsForClassEnrollment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "StudentRequestsForClassEnrollment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_StudentRequestsForClassEnrollment_UserId",
                table: "StudentRequestsForClassEnrollment",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_StudentRequestsForClassEnrollment_Users_UserId",
                table: "StudentRequestsForClassEnrollment",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
