using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RemoveOrderAddBasketId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_transactions_order_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "order_id",
                table: "transactions");

            migrationBuilder.AddColumn<string>(
                name: "basket_id",
                table: "transactions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            /*
            migrationBuilder.AddColumn<string>(
                name: "request_hash",
                table: "transaction_details",
                type: "text",
                nullable: true);
            */

            migrationBuilder.AlterColumn<string>(
                name: "card_type",
                table: "bin_codes",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "card_association",
                table: "bin_codes",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_basket_id",
                table: "transactions",
                column: "basket_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_transactions_basket_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "basket_id",
                table: "transactions");

            /*
            migrationBuilder.DropColumn(
                name: "request_hash",
                table: "transaction_details");
            */

            migrationBuilder.AddColumn<string>(
                name: "order_id",
                table: "transactions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "card_type",
                table: "bin_codes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "card_association",
                table: "bin_codes",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_order_id",
                table: "transactions",
                column: "order_id",
                unique: true);
        }
    }
}
