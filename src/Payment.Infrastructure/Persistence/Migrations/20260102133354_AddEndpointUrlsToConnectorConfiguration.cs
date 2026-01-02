using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEndpointUrlsToConnectorConfiguration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "api_endpoint_url",
                table: "connector_configurations",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "three_d_secure_endpoint_url",
                table: "connector_configurations",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "api_endpoint_url",
                table: "connector_configurations");

            migrationBuilder.DropColumn(
                name: "three_d_secure_endpoint_url",
                table: "connector_configurations");
        }
    }
}
