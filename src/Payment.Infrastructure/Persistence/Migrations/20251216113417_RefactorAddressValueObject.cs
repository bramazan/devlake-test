using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class RefactorAddressValueObject : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "District",
                table: "Merchants",
                newName: "district");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "Merchants",
                newName: "city");

            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Merchants",
                newName: "address");

            migrationBuilder.RenameColumn(
                name: "District",
                table: "addresses",
                newName: "district");

            migrationBuilder.RenameColumn(
                name: "Country",
                table: "addresses",
                newName: "country");

            migrationBuilder.RenameColumn(
                name: "City",
                table: "addresses",
                newName: "city");

            migrationBuilder.RenameColumn(
                name: "PostalCode",
                table: "addresses",
                newName: "postal_code");

            migrationBuilder.RenameColumn(
                name: "AddressLine",
                table: "addresses",
                newName: "address_line");

            migrationBuilder.AlterColumn<string>(
                name: "district",
                table: "Merchants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<string>(
                name: "country",
                table: "Merchants",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                defaultValue: "TUR");

            migrationBuilder.AddColumn<string>(
                name: "postal_code",
                table: "Merchants",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "country",
                table: "Merchants");

            migrationBuilder.DropColumn(
                name: "postal_code",
                table: "Merchants");

            migrationBuilder.RenameColumn(
                name: "district",
                table: "Merchants",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "Merchants",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "address",
                table: "Merchants",
                newName: "Address");

            migrationBuilder.RenameColumn(
                name: "district",
                table: "addresses",
                newName: "District");

            migrationBuilder.RenameColumn(
                name: "country",
                table: "addresses",
                newName: "Country");

            migrationBuilder.RenameColumn(
                name: "city",
                table: "addresses",
                newName: "City");

            migrationBuilder.RenameColumn(
                name: "postal_code",
                table: "addresses",
                newName: "PostalCode");

            migrationBuilder.RenameColumn(
                name: "address_line",
                table: "addresses",
                newName: "AddressLine");

            migrationBuilder.AlterColumn<string>(
                name: "District",
                table: "Merchants",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100,
                oldNullable: true);
        }
    }
}
