using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class QuickMapSignals : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Emotes",
                table: "CampaignMaps",
                type: "character varying(8000)",
                maxLength: 8000,
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PingAngle",
                table: "CampaignMaps",
                type: "double precision",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PingKind",
                table: "CampaignMaps",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Emotes",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "PingAngle",
                table: "CampaignMaps");

            migrationBuilder.DropColumn(
                name: "PingKind",
                table: "CampaignMaps");
        }
    }
}
