using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Modules.Budgets.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeEntities : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_Categories_CategoryId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.DropTable(
                name: "BudgetPlans",
                schema: "budgets");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_CategoryId_Date",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                schema: "budgets",
                table: "Expenses",
                newName: "CategoryBudgetId");

            migrationBuilder.AlterColumn<DateOnly>(
                name: "Date",
                schema: "budgets",
                table: "Expenses",
                type: "date",
                nullable: false,
                oldClrType: typeof(DateTimeOffset),
                oldType: "timestamp with time zone");

            migrationBuilder.CreateTable(
                name: "BudgetPeriods",
                schema: "budgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    OwnedUserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Month = table.Column<int>(type: "integer", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DateledDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetPeriods", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "CategoryBudgets",
                schema: "budgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    BudgetPeriodId = table.Column<Guid>(type: "uuid", nullable: false),
                    PlannedAmount = table.Column<decimal>(type: "numeric(18,2)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DateledDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryBudgets", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryBudgets_BudgetPeriods_BudgetPeriodId",
                        column: x => x.BudgetPeriodId,
                        principalSchema: "budgets",
                        principalTable: "BudgetPeriods",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryBudgets_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "budgets",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryBudgetId",
                schema: "budgets",
                table: "Expenses",
                column: "CategoryBudgetId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CreatedAt",
                schema: "budgets",
                table: "Expenses",
                column: "CreatedAt");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_OwnerUserId",
                schema: "budgets",
                table: "Expenses",
                column: "OwnerUserId");

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_OwnerUserId_CreatedAt",
                schema: "budgets",
                table: "Expenses",
                columns: new[] { "OwnerUserId", "CreatedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_BudgetPeriods_OwnedUserId",
                schema: "budgets",
                table: "BudgetPeriods",
                column: "OwnedUserId");

            migrationBuilder.CreateIndex(
                name: "IX_BudgetPeriods_OwnedUserId_Month_Year",
                schema: "budgets",
                table: "BudgetPeriods",
                columns: new[] { "OwnedUserId", "Month", "Year" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryBudgets_BudgetPeriodId",
                schema: "budgets",
                table: "CategoryBudgets",
                column: "BudgetPeriodId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryBudgets_BudgetPeriodId_CategoryId",
                schema: "budgets",
                table: "CategoryBudgets",
                columns: new[] { "BudgetPeriodId", "CategoryId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CategoryBudgets_CategoryId",
                schema: "budgets",
                table: "CategoryBudgets",
                column: "CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Expenses_CategoryBudgets_CategoryBudgetId",
                schema: "budgets",
                table: "Expenses",
                column: "CategoryBudgetId",
                principalSchema: "budgets",
                principalTable: "CategoryBudgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Expenses_CategoryBudgets_CategoryBudgetId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.DropTable(
                name: "CategoryBudgets",
                schema: "budgets");

            migrationBuilder.DropTable(
                name: "BudgetPeriods",
                schema: "budgets");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_CategoryBudgetId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_CreatedAt",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_OwnerUserId",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.DropIndex(
                name: "IX_Expenses_OwnerUserId_CreatedAt",
                schema: "budgets",
                table: "Expenses");

            migrationBuilder.RenameColumn(
                name: "CategoryBudgetId",
                schema: "budgets",
                table: "Expenses",
                newName: "CategoryId");

            migrationBuilder.AlterColumn<DateTimeOffset>(
                name: "Date",
                schema: "budgets",
                table: "Expenses",
                type: "timestamp with time zone",
                nullable: false,
                oldClrType: typeof(DateOnly),
                oldType: "date");

            migrationBuilder.CreateTable(
                name: "BudgetPlans",
                schema: "budgets",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    DateledDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    IsDeleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Month = table.Column<int>(type: "integer", nullable: false),
                    PlannedAmount = table.Column<decimal>(type: "numeric", nullable: false),
                    Year = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BudgetPlans", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BudgetPlans_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalSchema: "budgets",
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Expenses_CategoryId_Date",
                schema: "budgets",
                table: "Expenses",
                columns: new[] { "CategoryId", "Date" });

            migrationBuilder.CreateIndex(
                name: "IX_BudgetPlans_CategoryId_Month_Year",
                schema: "budgets",
                table: "BudgetPlans",
                columns: new[] { "CategoryId", "Month", "Year" },
                unique: true);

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
    }
}
