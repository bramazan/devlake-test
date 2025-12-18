using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchantHierarchy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "parent_id",
                table: "merchants",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_merchants_parent_id",
                table: "merchants",
                column: "parent_id");

            migrationBuilder.AddForeignKey(
                name: "fk_merchants_merchants_parent_id",
                table: "merchants",
                column: "parent_id",
                principalTable: "merchants",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_merchants_merchants_parent_id",
                table: "merchants");

            migrationBuilder.DropIndex(
                name: "ix_merchants_parent_id",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "parent_id",
                table: "merchants");
        }
    }
}
