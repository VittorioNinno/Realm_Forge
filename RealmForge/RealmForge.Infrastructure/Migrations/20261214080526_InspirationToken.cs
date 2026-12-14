using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InspirationToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Inspired",
                table: "CampaignRolls",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "InspirationAt",
                table: "CampaignMaps",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "InspirationFromTokenId",
                table: "CampaignMaps",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InspirationKind",
                table: "CampaignMaps",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "InspirationToTokenId",
                table: "CampaignMaps",
                type: "uuid",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Inspired",
                table: "CampaignRolls");

            migrationBuilder.DropColumn(
                name: "InspirationAt",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "InspirationFromTokenId",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "InspirationKind",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "InspirationToTokenId",
                table: "CampaignMaps");
        }
    }
}
