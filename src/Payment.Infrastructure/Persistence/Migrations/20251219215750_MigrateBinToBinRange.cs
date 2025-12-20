using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class MigrateBinToBinRange : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_bins_bin_code",
                table: "bins");

            migrationBuilder.DropColumn(
                name: "bin_code",
                table: "bins");

            migrationBuilder.AddColumn<long>(
                name: "bin_range_max",
                table: "bins",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "bin_range_min",
                table: "bins",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.CreateIndex(
                name: "IX_Bins_BinRange",
                table: "bins",
                columns: new[] { "bin_range_min", "bin_range_max" });

            migrationBuilder.AddCheckConstraint(
                name: "CK_Bins_RangeValid",
                table: "bins",
                sql: "bin_range_min <= bin_range_max");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Bins_BinRange",
                table: "bins");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Bins_RangeValid",
                table: "bins");

            migrationBuilder.DropColumn(
                name: "bin_range_max",
                table: "bins");

            migrationBuilder.DropColumn(
                name: "bin_range_min",
                table: "bins");

            migrationBuilder.AddColumn<string>(
                name: "bin_code",
                table: "bins",
                type: "character varying(8)",
                maxLength: 8,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "ix_bins_bin_code",
                table: "bins",
                column: "bin_code",
                unique: true);
        }
    }
}
