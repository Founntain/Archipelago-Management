using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AP.Backend.Database.Migrations;

/// <inheritdoc />
public partial class _20261215211338_Initial2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Password",
            table: "Archipelagoes",
            type: "TEXT",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Password",
            table: "Archipelagoes");
    }
}
