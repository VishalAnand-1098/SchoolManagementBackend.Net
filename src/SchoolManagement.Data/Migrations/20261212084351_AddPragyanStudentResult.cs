using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddPragyanStudentResult : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Division",
                table: "pragyan_students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Examination",
                table: "pragyan_students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "MaximumMarks",
                table: "pragyan_students",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ObtainedMarks",
                table: "pragyan_students",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PhotoData",
                table: "pragyan_students",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ResultStatus",
                table: "pragyan_students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Division",
                table: "pragyan_students");

            migrationBuilder.DropColumn(
                name: "Examination",
                table: "pragyan_students");

            migrationBuilder.DropColumn(
                name: "MaximumMarks",
                table: "pragyan_students");

            migrationBuilder.DropColumn(
                name: "ObtainedMarks",
                table: "pragyan_students");

            migrationBuilder.DropColumn(
                name: "PhotoData",
                table: "pragyan_students");

            migrationBuilder.DropColumn(
                name: "ResultStatus",
                table: "pragyan_students");
        }
    }
}
