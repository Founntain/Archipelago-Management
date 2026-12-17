using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AP.Backend.Database.Migrations;

/// <inheritdoc />
public partial class _20261217082623_StaffProperty : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "TetrioRole",
            table: "Users",
            type: "TEXT",
            nullable: false,
            defaultValue: "");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "TetrioRole",
            table: "Users");
    }
}
