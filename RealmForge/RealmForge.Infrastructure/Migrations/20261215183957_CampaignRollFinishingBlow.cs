using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CampaignRollFinishingBlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Damage",
                table: "CampaignRolls",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "FinishingBlow",
                table: "CampaignRolls",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Damage",
                table: "CampaignRolls");

            migrationBuilder.DropColumn(
                name: "FinishingBlow",
                table: "CampaignRolls");
        }
    }
}
