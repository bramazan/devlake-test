using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddDccFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "cardholder_amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "cardholder_currency",
                table: "transactions",
                type: "character varying(3)",
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "dcc_accepted",
                table: "transactions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "dcc_exchange_rate",
                table: "transactions",
                type: "numeric(10,6)",
                precision: 10,
                scale: 6,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "dcc_markup_amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "dcc_spread_rate",
                table: "transactions",
                type: "numeric(6,4)",
                precision: 6,
                scale: 4,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "dcc_enabled",
                table: "merchants",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "dcc_markup_rate",
                table: "merchants",
                type: "numeric(6,4)",
                precision: 6,
                scale: 4,
                nullable: false,
                defaultValue: 0.035m);

            migrationBuilder.CreateIndex(
                name: "idx_transactions_cardholder_currency",
                table: "transactions",
                column: "cardholder_currency",
                filter: "cardholder_currency IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "idx_transactions_dcc_accepted",
                table: "transactions",
                column: "dcc_accepted",
                filter: "dcc_accepted = true");

            migrationBuilder.CreateIndex(
                name: "idx_merchants_dcc_enabled",
                table: "merchants",
                column: "dcc_enabled",
                filter: "dcc_enabled = true");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_transactions_cardholder_currency",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_transactions_dcc_accepted",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_merchants_dcc_enabled",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "cardholder_amount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "cardholder_currency",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "dcc_accepted",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "dcc_exchange_rate",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "dcc_markup_amount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "dcc_spread_rate",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "dcc_enabled",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "dcc_markup_rate",
                table: "merchants");
        }
    }
}
