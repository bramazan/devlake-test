using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveSplitRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            /*
            migrationBuilder.DropTable(
                name: "SplitRules");
            */

            migrationBuilder.RenameTable(
                name: "TransactionSplits",
                newName: "transaction_splits");

            migrationBuilder.RenameTable(
                name: "PaymentLinks",
                newName: "payment_links");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameTable(
                name: "transaction_splits",
                newName: "TransactionSplits");

            migrationBuilder.RenameTable(
                name: "payment_links",
                newName: "PaymentLinks");

            migrationBuilder.CreateTable(
                name: "SplitRules",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    fixed_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    percentage = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    receiver_role = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_split_rules", x => x.id);
                    table.ForeignKey(
                        name: "fk_split_rules_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_split_rules_merchant_id",
                table: "SplitRules",
                column: "merchant_id");
        }
    }
}
