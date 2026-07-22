using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SchoolManagement.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddStudentAckEnrollmentSubjects : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_students_EnrollmentNo_SessionId",
                table: "students");

            migrationBuilder.AddColumn<string>(
                name: "AcknowledgementNo",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Address",
                table: "students",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            // Backfill unique ACK numbers for existing rows before unique index.
            migrationBuilder.Sql("""
                UPDATE students AS s
                SET "AcknowledgementNo" = x.ack
                FROM (
                    SELECT "Id",
                           'ACK' || LPAD((ROW_NUMBER() OVER (ORDER BY "CreatedDate"))::text, 8, '0') AS ack
                    FROM students
                    WHERE "AcknowledgementNo" IS NULL OR "AcknowledgementNo" = ''
                ) AS x
                WHERE s."Id" = x."Id";
                """);

            migrationBuilder.CreateTable(
                name: "student_subjects",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    StudentId = table.Column<Guid>(type: "uuid", nullable: false),
                    SubjectId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_student_subjects", x => x.Id);
                    table.ForeignKey(
                        name: "FK_student_subjects_students_StudentId",
                        column: x => x.StudentId,
                        principalTable: "students",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_student_subjects_subjects_SubjectId",
                        column: x => x.SubjectId,
                        principalTable: "subjects",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_students_AcknowledgementNo",
                table: "students",
                column: "AcknowledgementNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_EnrollmentNo_SessionId",
                table: "students",
                columns: new[] { "EnrollmentNo", "SessionId" },
                unique: true,
                filter: "\"EnrollmentNo\" <> ''");

            migrationBuilder.CreateIndex(
                name: "IX_student_subjects_StudentId_SubjectId",
                table: "student_subjects",
                columns: new[] { "StudentId", "SubjectId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_student_subjects_SubjectId",
                table: "student_subjects",
                column: "SubjectId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "student_subjects");

            migrationBuilder.DropIndex(
                name: "IX_students_AcknowledgementNo",
                table: "students");

            migrationBuilder.DropIndex(
                name: "IX_students_EnrollmentNo_SessionId",
                table: "students");

            migrationBuilder.DropColumn(
                name: "AcknowledgementNo",
                table: "students");

            migrationBuilder.DropColumn(
                name: "Address",
                table: "students");

            migrationBuilder.CreateIndex(
                name: "IX_students_EnrollmentNo_SessionId",
                table: "students",
                columns: new[] { "EnrollmentNo", "SessionId" },
                unique: true);
        }
    }
}
