using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixTransactionEntityAndLogging : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_transactions_transaction_details_details_transaction_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_details_transaction_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "details_transaction_id",
                table: "transactions");

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "transactions",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "transactions");

            migrationBuilder.AddColumn<Guid>(
                name: "details_transaction_id",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_details_transaction_id",
                table: "transactions",
                column: "details_transaction_id");

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_transaction_details_details_transaction_id",
                table: "transactions",
                column: "details_transaction_id",
                principalTable: "transaction_details",
                principalColumn: "transaction_id");
        }
    }
}
