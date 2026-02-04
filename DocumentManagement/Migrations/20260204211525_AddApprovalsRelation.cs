using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DocumentManagement.Migrations
{
    /// <inheritdoc />
    public partial class AddApprovalsRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PerformedById",
                table: "DocumentApprovals",
                type: "uniqueidentifier",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_DocumentApprovals_DocumentId",
                table: "DocumentApprovals",
                column: "DocumentId");

            migrationBuilder.AddForeignKey(
                name: "FK_DocumentApprovals_Documents_DocumentId",
                table: "DocumentApprovals",
                column: "DocumentId",
                principalTable: "Documents",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DocumentApprovals_Documents_DocumentId",
                table: "DocumentApprovals");

            migrationBuilder.DropIndex(
                name: "IX_DocumentApprovals_DocumentId",
                table: "DocumentApprovals");

            migrationBuilder.DropColumn(
                name: "PerformedById",
                table: "DocumentApprovals");
        }
    }
}
