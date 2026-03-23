using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Budgets.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixDeletePolicy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Categories_CategoryId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Categories_CategoryId",
                schema: "budgets",
                table: "Expenses",
                column: "CategoryId",
                principalSchema: "budgets",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Categories_CategoryId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_Categories_CategoryId",
                schema: "budgets",
                table: "Expenses",
                column: "CategoryId",
                principalSchema: "budgets",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
