using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Qec.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class changed_datatype_of_similarity_score : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<double>(
                name: "SimilarityScore",
                table: "AssignmentSubmissions",
                type: "float",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "SimilarityScore",
                table: "AssignmentSubmissions",
                type: "int",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");
        }
    }
}
