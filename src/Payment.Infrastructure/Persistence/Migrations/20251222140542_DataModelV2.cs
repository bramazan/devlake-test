using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DataModelV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers");

            migrationBuilder.DropForeignKey(
                name: "fk_transactions_addresses_billing_address_id",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "fk_transactions_addresses_shipping_address_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_transactions_cardholder_currency",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_billing_address_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_transactions_shipping_address_id",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_merchants_dcc_enabled",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "billing_address_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "commission_amount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "commission_rate",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "paid_amount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "payment_method",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "provider_transaction_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "shipping_address_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "sub_merchant_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "address_address_line",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "address_city",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "address_country",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "address_postal_code",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "contact_phone",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "dcc_enabled",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "dcc_markup_rate",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "email",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "mcc",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "preferred_bank_code",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "settings",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "status",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "identity_number",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "locale",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "name",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "surname",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "created_by",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "info_city",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "info_district",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "updated_by",
                table: "addresses");

            migrationBuilder.RenameColumn(
                name: "url",
                table: "merchants",
                newName: "legal_name");

            migrationBuilder.RenameColumn(
                name: "address_district",
                table: "merchants",
                newName: "tax_office");

            migrationBuilder.RenameColumn(
                name: "info_postal_code",
                table: "addresses",
                newName: "postal_code");

            migrationBuilder.RenameColumn(
                name: "info_country",
                table: "addresses",
                newName: "country");

            migrationBuilder.RenameColumn(
                name: "info_address_line",
                table: "addresses",
                newName: "address_line");

            migrationBuilder.AlterColumn<decimal>(
                name: "total_captured_amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m,
                oldClrType: typeof(decimal),
                oldType: "numeric");

            migrationBuilder.AlterColumn<string>(
                name: "masked_card_number",
                table: "transactions",
                type: "character varying(19)",
                maxLength: 19,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

            migrationBuilder.AlterColumn<string>(
                name: "external_id",
                table: "transactions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "error_message",
                table: "transactions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bank_code",
                table: "transactions",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "completed_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "description",
                table: "transactions",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is3d_secure",
                table: "transactions",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "merchants",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(250)",
                oldMaxLength: 250);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "merchants",
                type: "boolean",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "boolean");

            migrationBuilder.AddColumn<Guid>(
                name: "address_id",
                table: "merchants",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bkm_member_id",
                table: "merchants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "iban",
                table: "merchants",
                type: "character varying(34)",
                maxLength: 34,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "transaction_id1",
                table: "captures",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AlterColumn<Guid>(
                name: "transaction_id",
                table: "buyers",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "buyers",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<Guid>(
                name: "billing_address_id",
                table: "buyers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ip_address",
                table: "buyers",
                type: "character varying(45)",
                maxLength: 45,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "shipping_address_id",
                table: "buyers",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "contact_name",
                table: "addresses",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "postal_code",
                table: "addresses",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "city_code",
                table: "addresses",
                type: "character varying(10)",
                maxLength: 10,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "city_code1",
                table: "addresses",
                type: "character varying(10)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "cities",
                columns: table => new
                {
                    code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    country = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "TUR"),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cities", x => x.code);
                });

            migrationBuilder.CreateTable(
                name: "transaction_details",
                columns: table => new
                {
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    secure_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    md_status = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    cavv = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    eci = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    xid = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    three_ds_server_trans_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    three_d_session_id = table.Column<string>(type: "text", nullable: true),
                    three_d_initiated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    three_d_completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    error_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    error_message = table.Column<string>(type: "text", nullable: true),
                    provider_transaction_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    auth_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    host_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ip_address = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    custom_data = table.Column<string>(type: "jsonb", nullable: true),
                    provider_raw_response = table.Column<string>(type: "jsonb", nullable: true),
                    transaction_id1 = table.Column<Guid>(type: "uuid", nullable: false),
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_details", x => x.transaction_id);
                    table.ForeignKey(
                        name: "fk_transaction_details_transactions_transaction_id",
                        column: x => x.transaction_id,
                        principalTable: "transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_transaction_details_transactions_transaction_id1",
                        column: x => x.transaction_id1,
                        principalTable: "transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_transactions_bank_code",
                table: "transactions",
                column: "bank_code");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_address_id",
                table: "merchants",
                column: "address_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_is_active",
                table: "merchants",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_captures_transaction_id1",
                table: "captures",
                column: "transaction_id1");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_billing_address_id",
                table: "buyers",
                column: "billing_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_email",
                table: "buyers",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_shipping_address_id",
                table: "buyers",
                column: "shipping_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_addresses_address_type",
                table: "addresses",
                column: "address_type");

            migrationBuilder.CreateIndex(
                name: "ix_addresses_city_code",
                table: "addresses",
                column: "city_code");

            migrationBuilder.CreateIndex(
                name: "ix_addresses_city_code1",
                table: "addresses",
                column: "city_code1");

            migrationBuilder.CreateIndex(
                name: "ix_cities_name",
                table: "cities",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_details_transaction_id1",
                table: "transaction_details",
                column: "transaction_id1");

            migrationBuilder.AddForeignKey(
                name: "fk_addresses_cities_city_code",
                table: "addresses",
                column: "city_code",
                principalTable: "cities",
                principalColumn: "code",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_addresses_cities_city_code1",
                table: "addresses",
                column: "city_code1",
                principalTable: "cities",
                principalColumn: "code");

            migrationBuilder.AddForeignKey(
                name: "fk_buyers_addresses_billing_address_id",
                table: "buyers",
                column: "billing_address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_buyers_addresses_shipping_address_id",
                table: "buyers",
                column: "shipping_address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_captures_transactions_transaction_id1",
                table: "captures",
                column: "transaction_id1",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_merchants_addresses_address_id",
                table: "merchants",
                column: "address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_addresses_cities_city_code",
                table: "addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_addresses_cities_city_code1",
                table: "addresses");

            migrationBuilder.DropForeignKey(
                name: "fk_buyers_addresses_billing_address_id",
                table: "buyers");

            migrationBuilder.DropForeignKey(
                name: "fk_buyers_addresses_shipping_address_id",
                table: "buyers");

            migrationBuilder.DropForeignKey(
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers");

            migrationBuilder.DropForeignKey(
                name: "fk_captures_transactions_transaction_id1",
                table: "captures");

            migrationBuilder.DropForeignKey(
                name: "fk_merchants_addresses_address_id",
                table: "merchants");

            migrationBuilder.DropTable(
                name: "cities");

            migrationBuilder.DropTable(
                name: "transaction_details");

            migrationBuilder.DropIndex(
                name: "ix_transactions_bank_code",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "ix_merchants_address_id",
                table: "merchants");

            migrationBuilder.DropIndex(
                name: "ix_merchants_is_active",
                table: "merchants");

            migrationBuilder.DropIndex(
                name: "ix_captures_transaction_id1",
                table: "captures");

            migrationBuilder.DropIndex(
                name: "ix_buyers_billing_address_id",
                table: "buyers");

            migrationBuilder.DropIndex(
                name: "ix_buyers_email",
                table: "buyers");

            migrationBuilder.DropIndex(
                name: "ix_buyers_shipping_address_id",
                table: "buyers");

            migrationBuilder.DropIndex(
                name: "ix_addresses_address_type",
                table: "addresses");

            migrationBuilder.DropIndex(
                name: "ix_addresses_city_code",
                table: "addresses");

            migrationBuilder.DropIndex(
                name: "ix_addresses_city_code1",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "bank_code",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "completed_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "description",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "is3d_secure",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "address_id",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "bkm_member_id",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "iban",
                table: "merchants");

            migrationBuilder.DropColumn(
                name: "transaction_id1",
                table: "captures");

            migrationBuilder.DropColumn(
                name: "billing_address_id",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "ip_address",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "shipping_address_id",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "city_code",
                table: "addresses");

            migrationBuilder.DropColumn(
                name: "city_code1",
                table: "addresses");

            migrationBuilder.RenameColumn(
                name: "tax_office",
                table: "merchants",
                newName: "address_district");

            migrationBuilder.RenameColumn(
                name: "legal_name",
                table: "merchants",
                newName: "url");

            migrationBuilder.RenameColumn(
                name: "postal_code",
                table: "addresses",
                newName: "info_postal_code");

            migrationBuilder.RenameColumn(
                name: "country",
                table: "addresses",
                newName: "info_country");

            migrationBuilder.RenameColumn(
                name: "address_line",
                table: "addresses",
                newName: "info_address_line");

            migrationBuilder.AlterColumn<decimal>(
                name: "total_captured_amount",
                table: "transactions",
                type: "numeric",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(19,4)",
                oldPrecision: 19,
                oldScale: 4,
                oldDefaultValue: 0m);

            migrationBuilder.AlterColumn<string>(
                name: "masked_card_number",
                table: "transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(19)",
                oldMaxLength: 19);

            migrationBuilder.AlterColumn<string>(
                name: "external_id",
                table: "transactions",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "error_message",
                table: "transactions",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(500)",
                oldMaxLength: 500,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "billing_address_id",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "commission_amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "commission_rate",
                table: "transactions",
                type: "numeric(8,4)",
                precision: 8,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "paid_amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "payment_method",
                table: "transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "provider_transaction_id",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "shipping_address_id",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "sub_merchant_id",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "name",
                table: "merchants",
                type: "character varying(250)",
                maxLength: 250,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<bool>(
                name: "is_active",
                table: "merchants",
                type: "boolean",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "boolean",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "address_address_line",
                table: "merchants",
                type: "character varying(500)",
                maxLength: 500,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "address_city",
                table: "merchants",
                type: "character varying(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "address_country",
                table: "merchants",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "TUR");

            migrationBuilder.AddColumn<string>(
                name: "address_postal_code",
                table: "merchants",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "contact_phone",
                table: "merchants",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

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

            migrationBuilder.AddColumn<string>(
                name: "email",
                table: "merchants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "mcc",
                table: "merchants",
                type: "character varying(4)",
                maxLength: 4,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "preferred_bank_code",
                table: "merchants",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "settings",
                table: "merchants",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "status",
                table: "merchants",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<Guid>(
                name: "transaction_id",
                table: "buyers",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "email",
                table: "buyers",
                type: "character varying(255)",
                maxLength: 255,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(255)",
                oldMaxLength: 255,
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "identity_number",
                table: "buyers",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "buyers",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<string>(
                name: "locale",
                table: "buyers",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "buyers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "surname",
                table: "buyers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "contact_name",
                table: "addresses",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "info_postal_code",
                table: "addresses",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(10)",
                oldMaxLength: 10,
                oldNullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "created_by",
                table: "addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "info_city",
                table: "addresses",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "info_district",
                table: "addresses",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "updated_by",
                table: "addresses",
                type: "uuid",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "idx_transactions_cardholder_currency",
                table: "transactions",
                column: "cardholder_currency",
                filter: "cardholder_currency IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_billing_address_id",
                table: "transactions",
                column: "billing_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_shipping_address_id",
                table: "transactions",
                column: "shipping_address_id");

            migrationBuilder.CreateIndex(
                name: "idx_merchants_dcc_enabled",
                table: "merchants",
                column: "dcc_enabled",
                filter: "dcc_enabled = true");

            migrationBuilder.AddForeignKey(
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_addresses_billing_address_id",
                table: "transactions",
                column: "billing_address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "fk_transactions_addresses_shipping_address_id",
                table: "transactions",
                column: "shipping_address_id",
                principalTable: "addresses",
                principalColumn: "id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
