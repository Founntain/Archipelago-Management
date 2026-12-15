using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AP.Backend.Database.Migrations;

/// <inheritdoc />
public partial class _20261215201014_Initial : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Archipelagoes",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Name = table.Column<string>(type: "TEXT", nullable: false),
                Description = table.Column<string>(type: "TEXT", nullable: true),
                InterestCheckStart = table.Column<DateTime>(type: "TEXT", nullable: false),
                InterestCheckEnd = table.Column<DateTime>(type: "TEXT", nullable: false),
                StartDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                IsStarted = table.Column<bool>(type: "INTEGER", nullable: false),
                IsFinished = table.Column<bool>(type: "INTEGER", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Archipelagoes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Users",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Username = table.Column<string>(type: "TEXT", nullable: false),
                TetrioId = table.Column<string>(type: "TEXT", nullable: false),
                IsTetrioSupporter = table.Column<bool>(type: "INTEGER", nullable: false),
                SessionToken = table.Column<Guid>(type: "TEXT", nullable: true),
                IsAdmin = table.Column<bool>(type: "INTEGER", nullable: false),
                DiscordId = table.Column<string>(type: "TEXT", nullable: false),
                AvatarHash = table.Column<string>(type: "TEXT", nullable: true),
                AccessToken = table.Column<string>(type: "TEXT", nullable: true),
                RefreshToken = table.Column<string>(type: "TEXT", nullable: true),
                ExpiresAt = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Users", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ArchipelagoUser",
            columns: table => new
            {
                ArchipelagosId = table.Column<Guid>(type: "TEXT", nullable: false),
                ParticipantsId = table.Column<Guid>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ArchipelagoUser", x => new { x.ArchipelagosId, x.ParticipantsId });
                table.ForeignKey(
                    name: "FK_ArchipelagoUser_Archipelagoes_ArchipelagosId",
                    column: x => x.ArchipelagosId,
                    principalTable: "Archipelagoes",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_ArchipelagoUser_Users_ParticipantsId",
                    column: x => x.ParticipantsId,
                    principalTable: "Users",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ArchipelagoUser_ParticipantsId",
            table: "ArchipelagoUser",
            column: "ParticipantsId");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ArchipelagoUser");

        migrationBuilder.DropTable(
            name: "Archipelagoes");

        migrationBuilder.DropTable(
            name: "Users");
    }
}
