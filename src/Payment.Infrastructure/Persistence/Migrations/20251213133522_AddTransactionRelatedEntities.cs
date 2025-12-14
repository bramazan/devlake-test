using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTransactionRelatedEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BankResponseCode",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "BankResponseMessage",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CardHolderName",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "CardNumberMasked",
                table: "Transactions");

            migrationBuilder.RenameTable(
                name: "Transactions",
                newName: "transactions");

            migrationBuilder.RenameColumn(
                name: "BankTransactionId",
                table: "transactions",
                newName: "ErrorMessage");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "transactions",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "transactions",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(18,2)");

            migrationBuilder.AddColumn<Guid>(
                name: "BillingAddressId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "BuyerId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "CardId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "CommissionAmount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "CommissionRate",
                table: "transactions",
                type: "numeric(8,4)",
                precision: 8,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ConnectorConfigId",
                table: "transactions",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "CreatedBy",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ErrorCode",
                table: "transactions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ExternalId",
                table: "transactions",
                type: "character varying(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "InstallmentCount",
                table: "transactions",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OperationType",
                table: "transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "PaidAmount",
                table: "transactions",
                type: "numeric(19,4)",
                precision: 19,
                scale: 4,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<Guid>(
                name: "ParentTransactionId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "PaymentType",
                table: "transactions",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<Guid>(
                name: "ShippingAddressId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "SubMerchantId",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UpdatedBy",
                table: "transactions",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_transactions",
                table: "transactions",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "basket_items",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExternalId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_basket_items", x => x.Id);
                    table.ForeignKey(
                        name: "FK_basket_items_transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "buyers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TransactionId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Surname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    IdentityNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Locale = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_buyers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_buyers_transactions_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "transactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    AddressType = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    BuyerId = table.Column<Guid>(type: "uuid", nullable: true),
                    ContactName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    City = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    District = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Country = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "TUR"),
                    PostalCode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AddressLine = table.Column<string>(type: "text", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    UpdatedBy = table.Column<Guid>(type: "uuid", nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_addresses", x => x.Id);
                    table.ForeignKey(
                        name: "FK_addresses_buyers_BuyerId",
                        column: x => x.BuyerId,
                        principalTable: "buyers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "idx_transactions_connector_date",
                table: "transactions",
                columns: new[] { "ConnectorConfigId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "idx_transactions_merchant_status_date",
                table: "transactions",
                columns: new[] { "MerchantId", "Status", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_transactions_BillingAddressId",
                table: "transactions",
                column: "BillingAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_CreatedAt",
                table: "transactions",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_ExternalId",
                table: "transactions",
                column: "ExternalId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_MerchantId",
                table: "transactions",
                column: "MerchantId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_OrderId",
                table: "transactions",
                column: "OrderId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_transactions_ParentTransactionId",
                table: "transactions",
                column: "ParentTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_ShippingAddressId",
                table: "transactions",
                column: "ShippingAddressId");

            migrationBuilder.CreateIndex(
                name: "IX_transactions_Status",
                table: "transactions",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "idx_addresses_buyer_active",
                table: "addresses",
                column: "BuyerId",
                filter: "is_active = true");

            migrationBuilder.CreateIndex(
                name: "idx_addresses_type",
                table: "addresses",
                column: "AddressType");

            migrationBuilder.CreateIndex(
                name: "IX_basket_items_TransactionId",
                table: "basket_items",
                column: "TransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_buyers_TransactionId",
                table: "buyers",
                column: "TransactionId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_ConnectorConfigurations_ConnectorConfigId",
                table: "transactions",
                column: "ConnectorConfigId",
                principalTable: "ConnectorConfigurations",
                principalColumn: "ConfigurationId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_Merchants_MerchantId",
                table: "transactions",
                column: "MerchantId",
                principalTable: "Merchants",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_addresses_BillingAddressId",
                table: "transactions",
                column: "BillingAddressId",
                principalTable: "addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_addresses_ShippingAddressId",
                table: "transactions",
                column: "ShippingAddressId",
                principalTable: "addresses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_transactions_transactions_ParentTransactionId",
                table: "transactions",
                column: "ParentTransactionId",
                principalTable: "transactions",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_transactions_ConnectorConfigurations_ConnectorConfigId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_Merchants_MerchantId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_addresses_BillingAddressId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_addresses_ShippingAddressId",
                table: "transactions");

            migrationBuilder.DropForeignKey(
                name: "FK_transactions_transactions_ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropTable(
                name: "addresses");

            migrationBuilder.DropTable(
                name: "basket_items");

            migrationBuilder.DropTable(
                name: "buyers");

            migrationBuilder.DropPrimaryKey(
                name: "PK_transactions",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_transactions_connector_date",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "idx_transactions_merchant_status_date",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_BillingAddressId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_CreatedAt",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_ExternalId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_MerchantId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_OrderId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_ShippingAddressId",
                table: "transactions");

            migrationBuilder.DropIndex(
                name: "IX_transactions_Status",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "BillingAddressId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "BuyerId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "CardId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "CommissionAmount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "CommissionRate",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "ConnectorConfigId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "CreatedBy",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "ErrorCode",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "ExternalId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "InstallmentCount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "OperationType",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "ParentTransactionId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "PaymentType",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "ShippingAddressId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "SubMerchantId",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "UpdatedBy",
                table: "transactions");

            migrationBuilder.RenameTable(
                name: "transactions",
                newName: "Transactions");

            migrationBuilder.RenameColumn(
                name: "ErrorMessage",
                table: "Transactions",
                newName: "BankTransactionId");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Transactions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "OrderId",
                table: "Transactions",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<decimal>(
                name: "Amount",
                table: "Transactions",
                type: "numeric(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "numeric(19,4)",
                oldPrecision: 19,
                oldScale: 4);

            migrationBuilder.AddColumn<string>(
                name: "BankResponseCode",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "BankResponseMessage",
                table: "Transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CardHolderName",
                table: "Transactions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "CardNumberMasked",
                table: "Transactions",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Transactions",
                table: "Transactions",
                column: "Id");
        }
    }
}
