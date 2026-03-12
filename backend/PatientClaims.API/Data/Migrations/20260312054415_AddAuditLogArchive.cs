using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientClaims.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditLogArchive : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AuditLogsArchive",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EntityType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EntityId = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Action = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    OldValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NewValues = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ChangedFields = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Username = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    UserGuid = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    CompanyId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Notes = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    IPAddress = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    ChangedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AuditLogsArchive", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogsArchive_ArchivedAt",
                table: "AuditLogsArchive",
                column: "ArchivedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogsArchive_ChangedAt",
                table: "AuditLogsArchive",
                column: "ChangedAt");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogsArchive_CompanyId",
                table: "AuditLogsArchive",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogsArchive_EntityType_EntityId",
                table: "AuditLogsArchive",
                columns: new[] { "EntityType", "EntityId" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AuditLogsArchive");
        }
    }
}
