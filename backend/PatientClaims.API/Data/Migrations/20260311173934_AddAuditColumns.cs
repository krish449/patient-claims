using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PatientClaims.API.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddAuditColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "EntityName",
                table: "AuditLogs",
                newName: "EntityType");

            migrationBuilder.RenameColumn(
                name: "ChangedBy",
                table: "AuditLogs",
                newName: "Username");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLogs_EntityName_EntityId",
                table: "AuditLogs",
                newName: "IX_AuditLogs_EntityType_EntityId");

            migrationBuilder.AddColumn<Guid>(
                name: "CompanyId",
                table: "AuditLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Notes",
                table: "AuditLogs",
                type: "nvarchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserGuid",
                table: "AuditLogs",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_CompanyId",
                table: "AuditLogs",
                column: "CompanyId");

            migrationBuilder.CreateIndex(
                name: "IX_AuditLogs_UserGuid",
                table: "AuditLogs",
                column: "UserGuid");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_CompanyId",
                table: "AuditLogs");

            migrationBuilder.DropIndex(
                name: "IX_AuditLogs_UserGuid",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "CompanyId",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "Notes",
                table: "AuditLogs");

            migrationBuilder.DropColumn(
                name: "UserGuid",
                table: "AuditLogs");

            migrationBuilder.RenameColumn(
                name: "Username",
                table: "AuditLogs",
                newName: "ChangedBy");

            migrationBuilder.RenameColumn(
                name: "EntityType",
                table: "AuditLogs",
                newName: "EntityName");

            migrationBuilder.RenameIndex(
                name: "IX_AuditLogs_EntityType_EntityId",
                table: "AuditLogs",
                newName: "IX_AuditLogs_EntityName_EntityId");
        }
    }
}
