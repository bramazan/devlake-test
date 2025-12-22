using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBuyerPersonalInfo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "external_buyer_id",
                table: "buyers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "identity_number",
                table: "buyers",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "name",
                table: "buyers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "surname",
                table: "buyers",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "ix_buyers_external_buyer_id",
                table: "buyers",
                column: "external_buyer_id");

            migrationBuilder.CreateIndex(
                name: "ix_buyers_identity_number",
                table: "buyers",
                column: "identity_number");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_buyers_external_buyer_id",
                table: "buyers");

            migrationBuilder.DropIndex(
                name: "ix_buyers_identity_number",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "external_buyer_id",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "identity_number",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "name",
                table: "buyers");

            migrationBuilder.DropColumn(
                name: "surname",
                table: "buyers");
        }
    }
}
