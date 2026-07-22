using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class SimplifySessionClassSubject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Keep one subject per code before making Code globally unique.
            migrationBuilder.Sql("""
                DELETE FROM subjects s
                USING subjects d
                WHERE s."Code" = d."Code"
                  AND s."Id" < d."Id"
                  AND s."IsDeleted" = FALSE
                  AND d."IsDeleted" = FALSE;
                """);

            migrationBuilder.DropForeignKey(
                name: "FK_subjects_academic_classes_ClassId",
                table: "subjects");

            migrationBuilder.DropIndex(
                name: "IX_subjects_ClassId_Code",
                table: "subjects");

            migrationBuilder.DropIndex(
                name: "IX_academic_classes_Code",
                table: "academic_classes");

            migrationBuilder.DropColumn(
                name: "ClassId",
                table: "subjects");

            migrationBuilder.DropColumn(
                name: "IsCurrent",
                table: "academic_sessions");

            migrationBuilder.DropColumn(
                name: "Code",
                table: "academic_classes");

            migrationBuilder.DropColumn(
                name: "DisplayOrder",
                table: "academic_classes");

            migrationBuilder.CreateIndex(
                name: "IX_subjects_Code",
                table: "subjects",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_classes_Name",
                table: "academic_classes",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_subjects_Code",
                table: "subjects");

            migrationBuilder.DropIndex(
                name: "IX_academic_classes_Name",
                table: "academic_classes");

            migrationBuilder.AddColumn<Guid>(
                name: "ClassId",
                table: "subjects",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "IsCurrent",
                table: "academic_sessions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Code",
                table: "academic_classes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "DisplayOrder",
                table: "academic_classes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_subjects_ClassId_Code",
                table: "subjects",
                columns: new[] { "ClassId", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_classes_Code",
                table: "academic_classes",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_subjects_academic_classes_ClassId",
                table: "subjects",
                column: "ClassId",
                principalTable: "academic_classes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
