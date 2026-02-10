using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SimpleComplianceDemo.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "Compliance");

            migrationBuilder.CreateTable(
                name: "Tenants",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Subdomain = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TenantType = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsTenantActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true),
                    ConfigurationJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tenants", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Entities",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    IdentificationNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    TransactionValue = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    VerificationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    VerificationResult = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Entities", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Entities_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Compliance",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Role = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    FailedLoginAttempts = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    LockoutEndDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Users_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Compliance",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Approvals",
                schema: "Compliance",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    EntityId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ManagerId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IsApproved = table.Column<bool>(type: "bit", nullable: false),
                    Comments = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    DecisionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETUTCDATE()"),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false, defaultValue: false),
                    TenantId = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Approvals", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Approvals_Entities_EntityId",
                        column: x => x.EntityId,
                        principalSchema: "Compliance",
                        principalTable: "Entities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Approvals_Tenants_TenantId",
                        column: x => x.TenantId,
                        principalSchema: "Compliance",
                        principalTable: "Tenants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Approvals_Users_ManagerId",
                        column: x => x.ManagerId,
                        principalSchema: "Compliance",
                        principalTable: "Users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_DecisionDate",
                schema: "Compliance",
                table: "Approvals",
                column: "DecisionDate");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_EntityId",
                schema: "Compliance",
                table: "Approvals",
                column: "EntityId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_IsApproved",
                schema: "Compliance",
                table: "Approvals",
                column: "IsApproved");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_IsDeleted",
                schema: "Compliance",
                table: "Approvals",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_ManagerId",
                schema: "Compliance",
                table: "Approvals",
                column: "ManagerId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_TenantId",
                schema: "Compliance",
                table: "Approvals",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Approvals_TenantId_EntityId",
                schema: "Compliance",
                table: "Approvals",
                columns: new[] { "TenantId", "EntityId" });

            migrationBuilder.CreateIndex(
                name: "IX_Entities_CreatedDate",
                schema: "Compliance",
                table: "Entities",
                column: "CreatedDate");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_Email",
                schema: "Compliance",
                table: "Entities",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_IdentificationNumber",
                schema: "Compliance",
                table: "Entities",
                column: "IdentificationNumber");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_IsDeleted",
                schema: "Compliance",
                table: "Entities",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_Status",
                schema: "Compliance",
                table: "Entities",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_TenantId",
                schema: "Compliance",
                table: "Entities",
                column: "TenantId");

            migrationBuilder.CreateIndex(
                name: "IX_Entities_TenantId_Status",
                schema: "Compliance",
                table: "Entities",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_IsDeleted",
                schema: "Compliance",
                table: "Tenants",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_IsTenantActive",
                schema: "Compliance",
                table: "Tenants",
                column: "IsTenantActive");

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_Subdomain",
                schema: "Compliance",
                table: "Tenants",
                column: "Subdomain",
                unique: true,
                filter: "[Subdomain] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Tenants_TenantType",
                schema: "Compliance",
                table: "Tenants",
                column: "TenantType");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                schema: "Compliance",
                table: "Users",
                column: "Email");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email_TenantId",
                schema: "Compliance",
                table: "Users",
                columns: new[] { "Email", "TenantId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_IsDeleted",
                schema: "Compliance",
                table: "Users",
                column: "IsDeleted");

            migrationBuilder.CreateIndex(
                name: "IX_Users_LockoutEndDate",
                schema: "Compliance",
                table: "Users",
                column: "LockoutEndDate");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Role",
                schema: "Compliance",
                table: "Users",
                column: "Role");

            migrationBuilder.CreateIndex(
                name: "IX_Users_TenantId",
                schema: "Compliance",
                table: "Users",
                column: "TenantId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Approvals",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Entities",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Users",
                schema: "Compliance");

            migrationBuilder.DropTable(
                name: "Tenants",
                schema: "Compliance");
        }
    }
}
