using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class FixTransactionDetailsFk : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_transaction_details_transactions_transaction_id1",
                table: "transaction_details");

            migrationBuilder.DropIndex(
                name: "ix_transaction_details_transaction_id1",
                table: "transaction_details");

            migrationBuilder.DropColumn(
                name: "id",
                table: "transaction_details");

            migrationBuilder.DropColumn(
                name: "transaction_id1",
                table: "transaction_details");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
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

            migrationBuilder.AddColumn<Guid>(
                name: "id",
                table: "transaction_details",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "transaction_id1",
                table: "transaction_details",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "ix_transaction_details_transaction_id1",
                table: "transaction_details",
                column: "transaction_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_transaction_details_transactions_transaction_id1",
                table: "transaction_details",
                column: "transaction_id1",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
