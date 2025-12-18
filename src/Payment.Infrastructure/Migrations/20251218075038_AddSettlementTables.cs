using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddSettlementTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "commission_rates",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<Guid>(
                name: "merchant_id",
                table: "commission_rates",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "settlements",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    period_start = table.Column<DateOnly>(type: "date", nullable: false),
                    period_end = table.Column<DateOnly>(type: "date", nullable: false),
                    settlement_date = table.Column<DateOnly>(type: "date", nullable: false),
                    total_transactions = table.Column<int>(type: "integer", nullable: false),
                    total_refunds = table.Column<int>(type: "integer", nullable: false),
                    gross_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    total_commission = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    total_fixed_fees = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    net_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    calculated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_settlements", x => x.id);
                    table.ForeignKey(
                        name: "fk_settlements_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "settlement_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    settlement_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_date = table.Column<DateOnly>(type: "date", nullable: false),
                    item_type = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    gross_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    commission_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    commission_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    fixed_fee = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    net_amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_settlement_items", x => x.id);
                    table.ForeignKey(
                        name: "fk_settlement_items_settlements_settlement_id",
                        column: x => x.settlement_id,
                        principalTable: "settlements",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_settlement_items_transactions_transaction_id",
                        column: x => x.transaction_id,
                        principalTable: "transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_commission_rates_merchant_id",
                table: "commission_rates",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_items_settlement_id",
                table: "settlement_items",
                column: "settlement_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlement_items_settlement_id_transaction_id",
                table: "settlement_items",
                columns: new[] { "settlement_id", "transaction_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_settlement_items_transaction_id",
                table: "settlement_items",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlements_merchant_id",
                table: "settlements",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_settlements_merchant_id_period_start_period_end_currency",
                table: "settlements",
                columns: new[] { "merchant_id", "period_start", "period_end", "currency" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_settlements_period_start_period_end",
                table: "settlements",
                columns: new[] { "period_start", "period_end" });

            migrationBuilder.CreateIndex(
                name: "ix_settlements_settlement_date",
                table: "settlements",
                column: "settlement_date");

            migrationBuilder.CreateIndex(
                name: "ix_settlements_status",
                table: "settlements",
                column: "status");

            migrationBuilder.AddForeignKey(
                name: "fk_commission_rates_merchants_merchant_id",
                table: "commission_rates",
                column: "merchant_id",
                principalTable: "merchants",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_commission_rates_merchants_merchant_id",
                table: "commission_rates");

            migrationBuilder.DropTable(
                name: "settlement_items");

            migrationBuilder.DropTable(
                name: "settlements");

            migrationBuilder.DropIndex(
                name: "ix_commission_rates_merchant_id",
                table: "commission_rates");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "commission_rates");

            migrationBuilder.DropColumn(
                name: "merchant_id",
                table: "commission_rates");
        }
    }
}
