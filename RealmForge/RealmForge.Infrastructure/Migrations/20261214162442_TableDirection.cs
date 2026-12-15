using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TableDirection : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "EncounterId",
                table: "CampaignSoundScenes",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Use",
                table: "CampaignSoundScenes",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "CurtainAt",
                table: "Campaigns",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurtainHandoutId",
                table: "Campaigns",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CurtainMapId",
                table: "Campaigns",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SoundBeforeFight",
                table: "Campaigns",
                type: "character varying(400)",
                maxLength: 400,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Subtitle",
                table: "CampaignMaps",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EncounterId",
                table: "CampaignSoundScenes");

            migrationBuilder.DropColumn(
                name: "Use",
                table: "CampaignSoundScenes");

            migrationBuilder.DropColumn(
                name: "CurtainAt",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CurtainHandoutId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "CurtainMapId",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "SoundBeforeFight",
                table: "Campaigns");

            migrationBuilder.DropColumn(
                name: "Subtitle",
                table: "CampaignMaps");
        }
    }
}
