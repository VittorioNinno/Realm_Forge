using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RealmForge.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SessionSnapshots : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CampaignSessionSnapshots",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CampaignId = table.Column<Guid>(type: "uuid", nullable: false),
                    SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AuthorId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    Caption = table.Column<string>(type: "character varying(140)", maxLength: 140, nullable: false),
                    MapName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    Image = table.Column<string>(type: "text", nullable: false),
                    Thumb = table.Column<string>(type: "text", nullable: false),
                    Width = table.Column<int>(type: "integer", nullable: false),
                    Height = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CampaignSessionSnapshots", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CampaignSessionSnapshots_CampaignSessions_SessionId",
                        column: x => x.SessionId,
                        principalTable: "CampaignSessions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CampaignSessionSnapshots_Campaigns_CampaignId",
                        column: x => x.CampaignId,
                        principalTable: "Campaigns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignSessionSnapshots_CampaignId_SessionId_CreatedAt",
                table: "CampaignSessionSnapshots",
                columns: new[] { "CampaignId", "SessionId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_CampaignSessionSnapshots_SessionId",
                table: "CampaignSessionSnapshots",
                column: "SessionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CampaignSessionSnapshots");
        }
    }
}
