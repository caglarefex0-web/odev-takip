using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdevTakip.Api.Migrations;

/// <inheritdoc />
public partial class _20261220225739_Classrooms : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Classrooms",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true),
                JoinCode = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                TeacherId = table.Column<string>(type: "TEXT", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Classrooms", x => x.Id);
                table.ForeignKey(
                    name: "FK_Classrooms_AspNetUsers_TeacherId",
                    column: x => x.TeacherId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ClassMemberships",
            columns: table => new
            {
                ClassroomId = table.Column<int>(type: "INTEGER", nullable: false),
                StudentId = table.Column<string>(type: "TEXT", nullable: false),
                JoinedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ClassMemberships", x => new { x.ClassroomId, x.StudentId });
                table.ForeignKey(
                    name: "FK_ClassMemberships_AspNetUsers_StudentId",
                    column: x => x.StudentId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ClassMemberships_Classrooms_ClassroomId",
                    column: x => x.ClassroomId,
                    principalTable: "Classrooms",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ClassMemberships_StudentId",
            table: "ClassMemberships",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_Classrooms_JoinCode",
            table: "Classrooms",
            column: "JoinCode",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Classrooms_TeacherId",
            table: "Classrooms",
            column: "TeacherId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ClassMemberships");

        migrationBuilder.DropTable(
            name: "Classrooms");
    }
}
