using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class TableFeats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RisksBroken",
                table: "UserDiceStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "RisksWithstood",
                table: "UserDiceStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "Summons",
                table: "UserDiceStats",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RisksBroken",
                table: "UserDiceStats");

            migrationBuilder.DropColumn(
                name: "RisksWithstood",
                table: "UserDiceStats");

            migrationBuilder.DropColumn(
                name: "Summons",
                table: "UserDiceStats");
        }
    }
}
