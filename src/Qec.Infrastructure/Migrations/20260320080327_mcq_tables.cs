using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class mcq_tables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "McqSubmissions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StudentId = table.Column<int>(type: "int", nullable: false),
                    McqAssessmentOnlineId = table.Column<int>(type: "int", nullable: false),
                    ObtainedMarks = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_McqSubmissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_McqSubmissions_McqAssessmentOnlines_McqAssessmentOnlineId",
                        column: x => x.McqAssessmentOnlineId,
                        principalTable: "McqAssessmentOnlines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "McqSubmissionAnswers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    McqSubmissionId = table.Column<int>(type: "int", nullable: false),
                    McqQuestionId = table.Column<int>(type: "int", nullable: false),
                    SelectedOption = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IsCorrect = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_McqSubmissionAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_McqSubmissionAnswers_McqSubmissions_McqSubmissionId",
                        column: x => x.McqSubmissionId,
                        principalTable: "McqSubmissions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_McqSubmissionAnswers_McqSubmissionId",
                table: "McqSubmissionAnswers",
                column: "McqSubmissionId");

            migrationBuilder.CreateIndex(
                name: "IX_McqSubmissions_McqAssessmentOnlineId",
                table: "McqSubmissions",
                column: "McqAssessmentOnlineId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "McqSubmissionAnswers");

            migrationBuilder.DropTable(
                name: "McqSubmissions");
        }
    }
}
