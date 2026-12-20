using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdevTakip.Api.Migrations;

/// <inheritdoc />
public partial class _20261220230726_Submissions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Submissions",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                AssignmentId = table.Column<int>(type: "INTEGER", nullable: false),
                StudentId = table.Column<string>(type: "TEXT", nullable: false),
                StoredName = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                FileName = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                Note = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                SubmittedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                Grade = table.Column<int>(type: "INTEGER", nullable: true),
                Feedback = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                GradedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Submissions", x => x.Id);
                table.ForeignKey(
                    name: "FK_Submissions_AspNetUsers_StudentId",
                    column: x => x.StudentId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_Submissions_Assignments_AssignmentId",
                    column: x => x.AssignmentId,
                    principalTable: "Assignments",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_AssignmentId_StudentId",
            table: "Submissions",
            columns: new[] { "AssignmentId", "StudentId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Submissions_StudentId",
            table: "Submissions",
            column: "StudentId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Submissions");
    }
}
