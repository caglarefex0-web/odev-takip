using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OdevTakip.Api.Migrations;

/// <inheritdoc />
public partial class _20261220231601_AssignmentReminder : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<DateTime>(
            name: "ReminderSentAt",
            table: "Assignments",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ReminderSentAt",
            table: "Assignments");
    }
}
