using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Identities.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIndexForPermission : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Permissions_Name",
                schema: "identities",
                table: "Permissions",
                column: "Name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Permissions_Name",
                schema: "identities",
                table: "Permissions");
        }
    }
}
