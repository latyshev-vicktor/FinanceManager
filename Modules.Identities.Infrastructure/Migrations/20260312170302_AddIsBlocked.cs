using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Identities.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsBlocked : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "IsBlocked",
                schema: "identities",
                table: "Users",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsDefault",
                schema: "identities",
                table: "Roles",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsBlocked",
                schema: "identities",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "IsDefault",
                schema: "identities",
                table: "Roles");
        }
    }
}
