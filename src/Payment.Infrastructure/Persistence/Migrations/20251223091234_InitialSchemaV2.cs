using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchemaV2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "banks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    logo_url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_banks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bin_codes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bin_min = table.Column<int>(type: "integer", nullable: false),
                    bin_max = table.Column<int>(type: "integer", nullable: false),
                    bank_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    bank_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    card_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    card_association = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_commercial = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bin_codes", x => x.id);
                });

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
                name: "payment_saga_states",
                columns: table => new
                {
                    correlation_id = table.Column<Guid>(type: "uuid", nullable: false),
                    current_state = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric", nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    created_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expiration_id = table.Column<Guid>(type: "uuid", nullable: true),
                    row_version = table.Column<byte[]>(type: "bytea", rowVersion: true, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_payment_saga_states", x => x.correlation_id);
                });

            migrationBuilder.CreateTable(
                name: "transaction_splits",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    platform_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    sub_merchant_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    remaining_amount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_splits", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "bank_commission_rates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_id = table.Column<Guid>(type: "uuid", nullable: false),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    card_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    installment_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    commission_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    fixed_fee = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                    valid_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    valid_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_bank_commission_rates", x => x.id);
                    table.ForeignKey(
                        name: "fk_bank_commission_rates_banks_bank_id",
                        column: x => x.bank_id,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "connectors",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    bank_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    type = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_connectors", x => x.id);
                    table.ForeignKey(
                        name: "fk_connectors_banks_bank_id",
                        column: x => x.bank_id,
                        principalTable: "banks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "addresses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    address_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    contact_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    city_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    country = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false, defaultValue: "TUR"),
                    address_line = table.Column<string>(type: "text", nullable: false),
                    postal_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    city_code1 = table.Column<string>(type: "character varying(10)", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_addresses", x => x.id);
                    table.ForeignKey(
                        name: "fk_addresses_cities_city_code",
                        column: x => x.city_code,
                        principalTable: "cities",
                        principalColumn: "code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_addresses_cities_city_code1",
                        column: x => x.city_code1,
                        principalTable: "cities",
                        principalColumn: "code");
                });

            migrationBuilder.CreateTable(
                name: "connector_configurations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    connector_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    mode = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false, defaultValue: "Test"),
                    api_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    secret_key = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    username = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    password = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    terminal_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    store_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    extra_credentials = table.Column<string>(type: "jsonb", nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_connector_configurations", x => x.id);
                    table.ForeignKey(
                        name: "fk_connector_configurations_connectors_connector_id",
                        column: x => x.connector_id,
                        principalTable: "connectors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "installment_info",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    connector_id = table.Column<Guid>(type: "uuid", nullable: false),
                    bin_prefix = table.Column<int>(type: "integer", nullable: false),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    is_commercial = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    options = table.Column<string>(type: "jsonb", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_installment_info", x => x.id);
                    table.ForeignKey(
                        name: "fk_installment_info_connectors_connector_id",
                        column: x => x.connector_id,
                        principalTable: "connectors",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "merchants",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    legal_name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    tax_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    tax_office = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    bkm_member_id = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    iban = table.Column<string>(type: "character varying(34)", maxLength: 34, nullable: true),
                    address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    is_marketplace = table.Column<bool>(type: "boolean", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchants", x => x.id);
                    table.ForeignKey(
                        name: "fk_merchants_addresses_address_id",
                        column: x => x.address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_merchants_merchants_parent_id",
                        column: x => x.parent_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "routing_rules",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    priority = table.Column<short>(type: "smallint", nullable: false),
                    target_connector_config_id = table.Column<Guid>(type: "uuid", nullable: false),
                    fallback_connector_config_id = table.Column<Guid>(type: "uuid", nullable: true),
                    conditions = table.Column<string>(type: "jsonb", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_routing_rules", x => x.id);
                    table.ForeignKey(
                        name: "fk_routing_rules_connector_configurations_fallback_connector_c",
                        column: x => x.fallback_connector_config_id,
                        principalTable: "connector_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_routing_rules_connector_configurations_target_connector_con",
                        column: x => x.target_connector_config_id,
                        principalTable: "connector_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "merchant_commission_rates",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    card_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    installment_count = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    commission_rate = table.Column<decimal>(type: "numeric(8,4)", precision: 8, scale: 4, nullable: false),
                    fixed_fee = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: true),
                    valid_from = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    valid_to = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_merchant_commission_rates", x => x.id);
                    table.ForeignKey(
                        name: "fk_merchant_commission_rates_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "api_logs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    correlation_id = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    direction = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    provider_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    url = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    method = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    request_body = table.Column<string>(type: "text", nullable: true),
                    response_body = table.Column<string>(type: "text", nullable: true),
                    http_status_code = table.Column<short>(type: "smallint", nullable: true),
                    latency_ms = table.Column<int>(type: "integer", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_api_logs", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "basket_items",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    price = table.Column<decimal>(type: "numeric(19,4)", nullable: false),
                    quantity = table.Column<short>(type: "smallint", nullable: false, defaultValue: (short)1),
                    external_id = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_basket_items", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "buyers",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    billing_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    shipping_address_id = table.Column<Guid>(type: "uuid", nullable: true),
                    external_buyer_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    surname = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    identity_number = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    email = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    phone = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    ip_address = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_buyers", x => x.id);
                    table.ForeignKey(
                        name: "fk_buyers_addresses_billing_address_id",
                        column: x => x.billing_address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "fk_buyers_addresses_shipping_address_id",
                        column: x => x.shipping_address_id,
                        principalTable: "addresses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "cards",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    buyer_id = table.Column<Guid>(type: "uuid", nullable: true),
                    card_token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    last4 = table.Column<string>(type: "char(4)", nullable: false),
                    bin_number = table.Column<int>(type: "integer", nullable: false),
                    card_association = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    card_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    expiry_month = table.Column<short>(type: "smallint", nullable: true),
                    expiry_year = table.Column<short>(type: "smallint", nullable: true),
                    holder_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    is_default = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cards", x => x.id);
                    table.ForeignKey(
                        name: "fk_cards_buyers_buyer_id",
                        column: x => x.buyer_id,
                        principalTable: "buyers",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "captures",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    provider_capture_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    transaction_id1 = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_captures", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "refunds",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(19,4)", nullable: false),
                    reason = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    provider_refund_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    error_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    error_message = table.Column<string>(type: "TEXT", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_refunds", x => x.id);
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
                    error_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    error_message = table.Column<string>(type: "text", nullable: true),
                    provider_transaction_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    auth_code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    host_reference = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ip_address = table.Column<string>(type: "character varying(45)", maxLength: 45, nullable: true),
                    custom_data = table.Column<string>(type: "jsonb", nullable: true),
                    provider_raw_response = table.Column<string>(type: "jsonb", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_details", x => x.transaction_id);
                });

            migrationBuilder.CreateTable(
                name: "transactions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    merchant_id = table.Column<Guid>(type: "uuid", nullable: false),
                    connector_config_id = table.Column<Guid>(type: "uuid", nullable: false),
                    buyer_id = table.Column<Guid>(type: "uuid", nullable: true),
                    card_id = table.Column<Guid>(type: "uuid", nullable: true),
                    order_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    external_id = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    description = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    amount = table.Column<decimal>(type: "numeric(19,4)", precision: 19, scale: 4, nullable: false),
                    currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    payment_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    installment_count = table.Column<int>(type: "integer", nullable: false),
                    is3d_secure = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    operation_type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    bank_code = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    masked_card_number = table.Column<string>(type: "character varying(19)", maxLength: 19, nullable: false),
                    card_brand = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    card_holder_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    completed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    details_transaction_id = table.Column<Guid>(type: "uuid", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transactions", x => x.id);
                    table.ForeignKey(
                        name: "fk_transactions_cards_card_id",
                        column: x => x.card_id,
                        principalTable: "cards",
                        principalColumn: "id");
                    table.ForeignKey(
                        name: "fk_transactions_connector_configurations_connector_config_id",
                        column: x => x.connector_config_id,
                        principalTable: "connector_configurations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transactions_merchants_merchant_id",
                        column: x => x.merchant_id,
                        principalTable: "merchants",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_transactions_transaction_details_details_transaction_id",
                        column: x => x.details_transaction_id,
                        principalTable: "transaction_details",
                        principalColumn: "transaction_id");
                });

            migrationBuilder.CreateTable(
                name: "transaction_history",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    transaction_id = table.Column<Guid>(type: "uuid", nullable: false),
                    previous_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    new_status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    message = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_transaction_history", x => x.id);
                    table.ForeignKey(
                        name: "fk_transaction_history_transactions_transaction_id",
                        column: x => x.transaction_id,
                        principalTable: "transactions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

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
                name: "ix_api_logs_transaction_id",
                table: "api_logs",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_bank_commission_rates_bank_id",
                table: "bank_commission_rates",
                column: "bank_id");

            migrationBuilder.CreateIndex(
                name: "ix_banks_code",
                table: "banks",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_basket_items_transaction_id",
                table: "basket_items",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "idx_bin_codes_range",
                table: "bin_codes",
                columns: new[] { "bin_min", "bin_max" });

            migrationBuilder.CreateIndex(
                name: "ix_buyers_billing_address_id",
                table: "buyers",
                column: "billing_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_email",
                table: "buyers",
                column: "email");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_external_buyer_id",
                table: "buyers",
                column: "external_buyer_id");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_identity_number",
                table: "buyers",
                column: "identity_number");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_shipping_address_id",
                table: "buyers",
                column: "shipping_address_id");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_transaction_id",
                table: "buyers",
                column: "transaction_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_captures_created_at",
                table: "captures",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_captures_status",
                table: "captures",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_captures_transaction_id",
                table: "captures",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_captures_transaction_id1",
                table: "captures",
                column: "transaction_id1");

            migrationBuilder.CreateIndex(
                name: "ix_cards_buyer_id",
                table: "cards",
                column: "buyer_id");

            migrationBuilder.CreateIndex(
                name: "ix_cards_card_token",
                table: "cards",
                column: "card_token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_cities_name",
                table: "cities",
                column: "name");

            migrationBuilder.CreateIndex(
                name: "ix_connector_configurations_connector_id",
                table: "connector_configurations",
                column: "connector_id");

            migrationBuilder.CreateIndex(
                name: "ix_connectors_bank_id",
                table: "connectors",
                column: "bank_id");

            migrationBuilder.CreateIndex(
                name: "ix_installment_info_connector_id_bin_prefix",
                table: "installment_info",
                columns: new[] { "connector_id", "bin_prefix" });

            migrationBuilder.CreateIndex(
                name: "ix_merchant_commission_rates_merchant_id",
                table: "merchant_commission_rates",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_address_id",
                table: "merchants",
                column: "address_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_is_active",
                table: "merchants",
                column: "is_active");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_parent_id",
                table: "merchants",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "ix_merchants_tax_id",
                table: "merchants",
                column: "tax_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_refunds_created_at",
                table: "refunds",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_status",
                table: "refunds",
                column: "status");

            migrationBuilder.CreateIndex(
                name: "ix_refunds_transaction_id",
                table: "refunds",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_routing_rules_fallback_connector_config_id",
                table: "routing_rules",
                column: "fallback_connector_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_routing_rules_priority",
                table: "routing_rules",
                column: "priority");

            migrationBuilder.CreateIndex(
                name: "ix_routing_rules_target_connector_config_id",
                table: "routing_rules",
                column: "target_connector_config_id");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_history_transaction_id",
                table: "transaction_history",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_transaction_splits_transaction_id",
                table: "transaction_splits",
                column: "transaction_id");

            migrationBuilder.CreateIndex(
                name: "idx_transactions_connector_date",
                table: "transactions",
                columns: new[] { "connector_config_id", "created_at" });

            migrationBuilder.CreateIndex(
                name: "idx_transactions_merchant_status_date",
                table: "transactions",
                columns: new[] { "merchant_id", "status", "created_at" });

            migrationBuilder.CreateIndex(
                name: "ix_transactions_bank_code",
                table: "transactions",
                column: "bank_code");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_card_id",
                table: "transactions",
                column: "card_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_created_at",
                table: "transactions",
                column: "created_at");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_details_transaction_id",
                table: "transactions",
                column: "details_transaction_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_external_id",
                table: "transactions",
                column: "external_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_merchant_id",
                table: "transactions",
                column: "merchant_id");

            migrationBuilder.CreateIndex(
                name: "ix_transactions_order_id",
                table: "transactions",
                column: "order_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_transactions_status",
                table: "transactions",
                column: "status");

            migrationBuilder.AddForeignKey(
                name: "fk_api_logs_transactions_transaction_id",
                table: "api_logs",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_basket_items_transactions_transaction_id",
                table: "basket_items",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "fk_captures_transactions_transaction_id",
                table: "captures",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_captures_transactions_transaction_id1",
                table: "captures",
                column: "transaction_id1",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_refunds_transactions_transaction_id",
                table: "refunds",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "fk_transaction_details_transactions_transaction_id",
                table: "transaction_details",
                column: "transaction_id",
                principalTable: "transactions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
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
                name: "fk_buyers_transactions_transaction_id",
                table: "buyers");

            migrationBuilder.DropForeignKey(
                name: "fk_transaction_details_transactions_transaction_id",
                table: "transaction_details");

            migrationBuilder.DropTable(
                name: "api_logs");

            migrationBuilder.DropTable(
                name: "bank_commission_rates");

            migrationBuilder.DropTable(
                name: "basket_items");

            migrationBuilder.DropTable(
                name: "bin_codes");

            migrationBuilder.DropTable(
                name: "captures");

            migrationBuilder.DropTable(
                name: "installment_info");

            migrationBuilder.DropTable(
                name: "merchant_commission_rates");

            migrationBuilder.DropTable(
                name: "payment_saga_states");

            migrationBuilder.DropTable(
                name: "refunds");

            migrationBuilder.DropTable(
                name: "routing_rules");

            migrationBuilder.DropTable(
                name: "transaction_history");

            migrationBuilder.DropTable(
                name: "transaction_splits");

            migrationBuilder.DropTable(
                name: "cities");

            migrationBuilder.DropTable(
                name: "transactions");

            migrationBuilder.DropTable(
                name: "cards");

            migrationBuilder.DropTable(
                name: "connector_configurations");

            migrationBuilder.DropTable(
                name: "merchants");

            migrationBuilder.DropTable(
                name: "transaction_details");

            migrationBuilder.DropTable(
                name: "buyers");

            migrationBuilder.DropTable(
                name: "connectors");

            migrationBuilder.DropTable(
                name: "addresses");

            migrationBuilder.DropTable(
                name: "banks");
        }
    }
}
