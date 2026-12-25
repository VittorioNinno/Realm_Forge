using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class CampaignTrophiesAndTokenFrames : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CampaignTrophyStats",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    Rolls = table.Column<int>(type: "integer", nullable: false),
                    NaturalTwenties = table.Column<int>(type: "integer", nullable: false),
                    FinishingBlows = table.Column<int>(type: "integer", nullable: false),
                    BossesDefeated = table.Column<int>(type: "integer", nullable: false),
                    PartyWipes = table.Column<int>(type: "integer", nullable: false),
                    RollsSinceWipe = table.Column<int>(type: "integer", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignTrophyStats", x => new { x.UserId, x.CampaignId });
                    table.ForeignKey(
                        name: "FK_CampaignTrophyStats_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserCampaignTrophies",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    Key = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    EarnedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Seen = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserCampaignTrophies", x => new { x.UserId, x.CampaignId, x.Key });
                    table.ForeignKey(
                        name: "FK_UserCampaignTrophies_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserTokenFrames",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Frame = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTokenFrames", x => x.UserId);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignTrophyStats_CampaignId",
                table: "CampaignTrophyStats",
                column: "CampaignId");

            migrationBuilder.CreateIndex(
                name: "IX_UserCampaignTrophies_CampaignId",
                table: "UserCampaignTrophies",
                column: "CampaignId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampaignTrophyStats");

            migrationBuilder.DropTable(
                name: "UserCampaignTrophies");

            migrationBuilder.DropTable(
                name: "UserTokenFrames");
        }
    }
}
