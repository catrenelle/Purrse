using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Purrse.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddBankSync : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "sync_connections",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Provider = table.Column<int>(type: "integer", nullable: false),
                    InstitutionName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    InstitutionId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    EncryptedAccessToken = table.Column<string>(type: "text", nullable: false),
                    PlaidItemId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    IsActive = table.Column<bool>(type: "boolean", nullable: false),
                    SyncIntervalMinutes = table.Column<int>(type: "integer", nullable: false),
                    LastSyncAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LastSyncError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_connections", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sync_connections_users_UserId",
                        column: x => x.UserId,
                        principalTable: "users",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "linked_accounts",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SyncConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    AccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    ExternalAccountId = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ExternalAccountName = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ExternalAccountType = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    ExternalAccountMask = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    LastKnownBalance = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: true),
                    IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LastSyncAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_linked_accounts", x => x.Id);
                    table.ForeignKey(
                        name: "FK_linked_accounts_accounts_AccountId",
                        column: x => x.AccountId,
                        principalTable: "accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_linked_accounts_sync_connections_SyncConnectionId",
                        column: x => x.SyncConnectionId,
                        principalTable: "sync_connections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "sync_logs",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    SyncConnectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    LinkedAccountId = table.Column<Guid>(type: "uuid", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    TransactionsFetched = table.Column<int>(type: "integer", nullable: false),
                    TransactionsImported = table.Column<int>(type: "integer", nullable: false),
                    TransactionsSkipped = table.Column<int>(type: "integer", nullable: false),
                    ErrorMessage = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    StartedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CompletedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Duration = table.Column<TimeSpan>(type: "interval", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sync_logs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_sync_logs_linked_accounts_LinkedAccountId",
                        column: x => x.LinkedAccountId,
                        principalTable: "linked_accounts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_sync_logs_sync_connections_SyncConnectionId",
                        column: x => x.SyncConnectionId,
                        principalTable: "sync_connections",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_linked_accounts_AccountId",
                table: "linked_accounts",
                column: "AccountId");

            migrationBuilder.CreateIndex(
                name: "IX_linked_accounts_SyncConnectionId_ExternalAccountId",
                table: "linked_accounts",
                columns: new[] { "SyncConnectionId", "ExternalAccountId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_sync_connections_PlaidItemId",
                table: "sync_connections",
                column: "PlaidItemId");

            migrationBuilder.CreateIndex(
                name: "IX_sync_connections_UserId",
                table: "sync_connections",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_LinkedAccountId",
                table: "sync_logs",
                column: "LinkedAccountId");

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_StartedAt",
                table: "sync_logs",
                column: "StartedAt");

            migrationBuilder.CreateIndex(
                name: "IX_sync_logs_SyncConnectionId",
                table: "sync_logs",
                column: "SyncConnectionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "sync_logs");

            migrationBuilder.DropTable(
                name: "linked_accounts");

            migrationBuilder.DropTable(
                name: "sync_connections");
        }
    }
}
