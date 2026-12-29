using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SessionsCatalogueScenes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "DiscordLanguage",
                table: "Campaigns",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.AddColumn<string>(
                name: "DiscordWebhook",
                table: "Campaigns",
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Scenes",
                table: "Campaigns",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Reminded",
                table: "CampaignSessions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Entry",
                table: "CampaignLoot",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContentVotes",
                columns: table => new
                {
                    EntityId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentVotes", x => new { x.EntityId, x.UserId });
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignSessions_ScheduledAt",
                table: "CampaignSessions",
                column: "ScheduledAt");

            migrationBuilder.CreateIndex(
                name: "IX_ContentVotes_UserId",
                table: "ContentVotes",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ContentVotes");

            migrationBuilder.DropIndex(
                name: "IX_CampaignSessions_ScheduledAt",
                table: "CampaignSessions");

            migrationBuilder.DropColumn(
                name: "Entry",
                table: "CampaignLoot");

            migrationBuilder.DropColumn(
                name: "Reminded",
                table: "CampaignSessions");

            migrationBuilder.DropColumn(
                name: "DiscordLanguage",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "DiscordWebhook",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "Scenes",
                table: "Campaigns");
        }
    }
}
