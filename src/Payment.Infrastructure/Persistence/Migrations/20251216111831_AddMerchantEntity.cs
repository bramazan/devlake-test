using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddMerchantEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_addresses_buyers_BuyerId",
                table: "addresses");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_transactions_ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_addresses_buyer_active",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "addresses");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Merchants",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Merchants",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "District",
                table: "Merchants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsMarketplace",
                table: "Merchants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Mcc",
                table: "Merchants",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "Merchants",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "City",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "District",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "IsMarketplace",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "Mcc",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "Merchants");

            migrationBuilder.AddColumn<Guid>(
                name: "ParentTransactionId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Merchants",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AddColumn<Guid>(
                name: "BuyerId",
                table: "addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_transactions_ParentTransactionId",
                table: "transactions",
                column: "ParentTransactionId");

            migrationBuilder.CreateIndex(
                name: "idx_addresses_buyer_active",
                table: "addresses",
                column: "BuyerId",
                filter: "is_active = true");

            migrationBuilder.AddForeignKey(
                name: "FK_addresses_buyers_BuyerId",
                table: "addresses",
                column: "BuyerId",
                principalTable: "buyers",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_transactions_ParentTransactionId",
                table: "transactions",
                column: "ParentTransactionId",
                principalTable: "transactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
