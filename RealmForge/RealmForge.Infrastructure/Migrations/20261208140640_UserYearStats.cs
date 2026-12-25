using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UserYearStats : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "UserYearStats",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Rolls = table.Column<int>(type: "integer", nullable: false),
                    NaturalTwenties = table.Column<int>(type: "integer", nullable: false),
                    NaturalOnes = table.Column<int>(type: "integer", nullable: false),
                    BestTotal = table.Column<int>(type: "integer", nullable: false),
                    BestLabel = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                    Dice = table.Column<string>(type: "jsonb", nullable: false),
                    Hours = table.Column<string>(type: "jsonb", nullable: false),
                    Characters = table.Column<string>(type: "jsonb", nullable: false),
                    Campaigns = table.Column<string>(type: "jsonb", nullable: false),
                    Days = table.Column<string>(type: "jsonb", nullable: false),
                    CharactersCreated = table.Column<int>(type: "integer", nullable: false),
                    LevelsGained = table.Column<int>(type: "integer", nullable: false),
                    HomebrewCreated = table.Column<int>(type: "integer", nullable: false),
                    HomebrewKinds = table.Column<string>(type: "jsonb", nullable: false),
                    CampaignsJoined = table.Column<int>(type: "integer", nullable: false),
                    SessionsPlayed = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserYearStats", x => new { x.UserId, x.Year });
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "UserYearStats");
        }
    }
}
