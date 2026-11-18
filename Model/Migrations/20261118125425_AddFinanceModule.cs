using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace LifeBalance.Models.Migrations
{
    public partial class AddFinanceModule : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Users",
                table: "Users");

            migrationBuilder.RenameTable(
                name: "Users",
                newName: "users");

            migrationBuilder.RenameIndex(
                name: "IX_Users_UserName",
                table: "users",
                newName: "IX_users_UserName");

            migrationBuilder.RenameIndex(
                name: "IX_Users_Email",
                table: "users",
                newName: "IX_users_Email");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "users",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "PK_users",
                table: "users",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "category",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    CategoryType = table.Column<int>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_category_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "financial_account",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    AccountType = table.Column<string>(maxLength: 30, nullable: false),
                    InitialBalance = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    Currency = table.Column<string>(maxLength: 3, nullable: false),
                    IsArchived = table.Column<bool>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_account", x => x.Id);
                    table.ForeignKey(
                        name: "FK_financial_account_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "savings_goal",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    Description = table.Column<string>(maxLength: 300, nullable: true),
                    TargetAmount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    Deadline = table.Column<DateTime>(type: "date", nullable: true),
                    CreatedAt = table.Column<DateTime>(nullable: false),
                    Status = table.Column<string>(maxLength: 15, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_savings_goal", x => x.Id);
                    table.ForeignKey(
                        name: "FK_savings_goal_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "budget",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: true),
                    AmountLimit = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    StartDate = table.Column<DateTime>(type: "date", nullable: false),
                    EndDate = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_budget", x => x.Id);
                    table.ForeignKey(
                        name: "FK_budget_category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_budget_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "financial_transaction",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    FinancialAccountId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false),
                    Type = table.Column<int>(nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    Description = table.Column<string>(maxLength: 200, nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "date", nullable: false),
                    CreatedAt = table.Column<DateTime>(nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_financial_transaction", x => x.Id);
                    table.ForeignKey(
                        name: "FK_financial_transaction_category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_financial_transaction_financial_account_FinancialAccountId",
                        column: x => x.FinancialAccountId,
                        principalTable: "financial_account",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "planned_payment",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    UserId = table.Column<Guid>(nullable: false),
                    CategoryId = table.Column<Guid>(nullable: false),
                    Name = table.Column<string>(maxLength: 100, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "date", nullable: false),
                    Status = table.Column<int>(nullable: false),
                    TransactionId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_planned_payment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_planned_payment_category_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "category",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planned_payment_financial_transaction_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "financial_transaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_planned_payment_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "savings_contribution",
                columns: table => new
                {
                    Id = table.Column<Guid>(nullable: false),
                    SavingsGoalId = table.Column<Guid>(nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,3)", nullable: false),
                    ContributionDate = table.Column<DateTime>(type: "date", nullable: false),
                    Note = table.Column<string>(maxLength: 200, nullable: true),
                    TransactionId = table.Column<Guid>(nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_savings_contribution", x => x.Id);
                    table.ForeignKey(
                        name: "FK_savings_contribution_savings_goal_SavingsGoalId",
                        column: x => x.SavingsGoalId,
                        principalTable: "savings_goal",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_savings_contribution_financial_transaction_TransactionId",
                        column: x => x.TransactionId,
                        principalTable: "financial_transaction",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_budget_CategoryId",
                table: "budget",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_budget_UserId",
                table: "budget",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_category_UserId",
                table: "category",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_financial_account_UserId",
                table: "financial_account",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_financial_transaction_CategoryId_TransactionDate",
                table: "financial_transaction",
                columns: new[] { "CategoryId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_financial_transaction_FinancialAccountId_TransactionDate",
                table: "financial_transaction",
                columns: new[] { "FinancialAccountId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_planned_payment_CategoryId",
                table: "planned_payment",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_planned_payment_TransactionId",
                table: "planned_payment",
                column: "TransactionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_planned_payment_UserId_Status_DueDate",
                table: "planned_payment",
                columns: new[] { "UserId", "Status", "DueDate" });

            migrationBuilder.CreateIndex(
                name: "IX_savings_contribution_SavingsGoalId",
                table: "savings_contribution",
                column: "SavingsGoalId");

            migrationBuilder.CreateIndex(
                name: "IX_savings_contribution_TransactionId",
                table: "savings_contribution",
                column: "TransactionId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_savings_goal_UserId",
                table: "savings_goal",
                column: "UserId");

            migrationBuilder.Sql(@"ALTER TABLE financial_transaction ADD CONSTRAINT ck_trx_amount CHECK (""Amount"" > 0);");
            migrationBuilder.Sql(@"ALTER TABLE budget ADD CONSTRAINT ck_budget_amount CHECK (""AmountLimit"" > 0);");
            migrationBuilder.Sql(@"ALTER TABLE budget ADD CONSTRAINT ck_budget_dates CHECK (""EndDate"" >= ""StartDate"");");
            migrationBuilder.Sql(@"ALTER TABLE planned_payment ADD CONSTRAINT ck_pp_amount CHECK (""Amount"" > 0);");
            migrationBuilder.Sql(@"ALTER TABLE planned_payment ADD CONSTRAINT ck_pp_paid_link CHECK ((""Status"" = 1) = (""TransactionId"" IS NOT NULL));");
            migrationBuilder.Sql(@"ALTER TABLE savings_goal ADD CONSTRAINT ck_goal_target CHECK (""TargetAmount"" > 0);");
            migrationBuilder.Sql(@"ALTER TABLE savings_contribution ADD CONSTRAINT ck_contrib_amount CHECK (""Amount"" > 0);");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "budget");

            migrationBuilder.DropTable(
                name: "planned_payment");

            migrationBuilder.DropTable(
                name: "savings_contribution");

            migrationBuilder.DropTable(
                name: "savings_goal");

            migrationBuilder.DropTable(
                name: "financial_transaction");

            migrationBuilder.DropTable(
                name: "category");

            migrationBuilder.DropTable(
                name: "financial_account");

            migrationBuilder.DropPrimaryKey(
                name: "PK_users",
                table: "users");

            migrationBuilder.RenameTable(
                name: "users",
                newName: "Users");

            migrationBuilder.RenameIndex(
                name: "IX_users_UserName",
                table: "Users",
                newName: "IX_Users_UserName");

            migrationBuilder.RenameIndex(
                name: "IX_users_Email",
                table: "Users",
                newName: "IX_Users_Email");

            migrationBuilder.AlterColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldMaxLength: 255);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Users",
                table: "Users",
                column: "Id");
        }
    }
}
