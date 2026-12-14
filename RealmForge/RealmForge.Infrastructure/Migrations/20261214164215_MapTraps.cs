using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MapTraps : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "TrapAt",
                table: "CampaignMaps",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TrapTokenId",
                table: "CampaignMaps",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TrapVictimId",
                table: "CampaignMaps",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TrapAt",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "TrapTokenId",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "TrapVictimId",
                table: "CampaignMaps");
        }
    }
}
