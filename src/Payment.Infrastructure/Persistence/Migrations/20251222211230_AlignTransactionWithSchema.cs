using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignTransactionWithSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "cavv",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "eci",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "error_code",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "error_message",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "md_status",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "three_d_completed_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "three_d_initiated_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "three_d_session_id",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "void_reason",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "voided_at",
                table: "transactions");

            migrationBuilder.DropColumn(
                name: "xid",
                table: "transactions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "cavv",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "eci",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "error_code",
                table: "transactions",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "error_message",
                table: "transactions",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "md_status",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "three_d_completed_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "three_d_initiated_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "three_d_session_id",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "void_reason",
                table: "transactions",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "voided_at",
                table: "transactions",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "xid",
                table: "transactions",
                type: "text",
                nullable: true);
        }
    }
}
