using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class RandomTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "CampaignRolls",
                type: "character varying(600)",
                maxLength: 600,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "RandomTableId",
                table: "CampaignRolls",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "RandomTables",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    Dice = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    Rows = table.Column<string>(type: "jsonb", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Ruleset = table.Column<int>(type: "integer", nullable: false),
                    IsOfficialSRD = table.Column<bool>(type: "boolean", nullable: false),
                    AuthorId = table.Column<string>(type: "text", nullable: true),
                    Source = table.Column<int>(type: "integer", nullable: true),
                    Visibility = table.Column<int>(type: "integer", nullable: false),
                    ForkedFromId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandomTables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RandomTableTranslations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RandomTableId = table.Column<Guid>(type: "uuid", nullable: false),
                    Language = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RandomTableTranslations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RandomTableTranslations_RandomTables_RandomTableId",
                        column: x => x.RandomTableId,
                        principalTable: "RandomTables",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_RandomTables_AuthorId",
                table: "RandomTables",
                column: "AuthorId");

            migrationBuilder.CreateIndex(
                name: "IX_RandomTableTranslations_RandomTableId_Language",
                table: "RandomTableTranslations",
                columns: new[] { "RandomTableId", "Language" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RandomTableTranslations");

            migrationBuilder.DropTable(
                name: "RandomTables");

            migrationBuilder.DropColumn(
                name: "RandomTableId",
                table: "CampaignRolls");

            migrationBuilder.AlterColumn<string>(
                name: "Note",
                table: "CampaignRolls",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(600)",
                oldMaxLength: 600,
                oldNullable: true);
        }
    }
}
