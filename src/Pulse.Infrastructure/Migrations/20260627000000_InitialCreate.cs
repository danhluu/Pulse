using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Pulse.Infrastructure.Migrations;

public partial class InitialCreate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Contacts",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Email = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                Name = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                SlackUserId = table.Column<string>(type: "TEXT", maxLength: 128, nullable: true),
                Role = table.Column<int>(type: "INTEGER", nullable: false),
                MessageCount = table.Column<int>(type: "INTEGER", nullable: false),
                LastContactAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Contacts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Messages",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                Source = table.Column<int>(type: "INTEGER", nullable: false),
                ExternalId = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                Subject = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                Body = table.Column<string>(type: "TEXT", maxLength: 4000, nullable: false),
                SenderEmail = table.Column<string>(type: "TEXT", maxLength: 320, nullable: false),
                SenderName = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                ChannelOrThread = table.Column<string>(type: "TEXT", maxLength: 256, nullable: false),
                ReceivedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                IsProcessed = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Messages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ActionTasks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                SourceMessageId = table.Column<Guid>(type: "TEXT", nullable: true),
                Title = table.Column<string>(type: "TEXT", maxLength: 512, nullable: false),
                Description = table.Column<string>(type: "TEXT", maxLength: 2000, nullable: true),
                Priority = table.Column<int>(type: "INTEGER", nullable: false),
                Deadline = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                IsCompleted = table.Column<bool>(type: "INTEGER", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                CompletedAt = table.Column<DateTime>(type: "TEXT", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ActionTasks", x => x.Id);
                table.ForeignKey(
                    name: "FK_ActionTasks_Messages_SourceMessageId",
                    column: x => x.SourceMessageId,
                    principalTable: "Messages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.SetNull);
            });

        migrationBuilder.CreateTable(
            name: "AnalysisResults",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "TEXT", nullable: false),
                MessageId = table.Column<Guid>(type: "TEXT", nullable: false),
                IsMentioned = table.Column<bool>(type: "INTEGER", nullable: false),
                IsActionRequired = table.Column<bool>(type: "INTEGER", nullable: false),
                IsFYI = table.Column<bool>(type: "INTEGER", nullable: false),
                IsWaitingForReply = table.Column<bool>(type: "INTEGER", nullable: false),
                HasRisk = table.Column<bool>(type: "INTEGER", nullable: false),
                Deadline = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                Priority = table.Column<int>(type: "INTEGER", nullable: false),
                MessageType = table.Column<int>(type: "INTEGER", nullable: false),
                Summary = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: false),
                SuggestedAction = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                RelevanceScore = table.Column<float>(type: "REAL", nullable: false),
                AnalyzedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AnalysisResults", x => x.Id);
                table.ForeignKey(
                    name: "FK_AnalysisResults_Messages_MessageId",
                    column: x => x.MessageId,
                    principalTable: "Messages",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.InsertData(
            table: "Contacts",
            columns: new[] { "Id", "Email", "LastContactAt", "MessageCount", "Name", "Role", "SlackUserId" },
            values: new object[,]
            {
                { new Guid("11111111-1111-1111-1111-111111111111"), "boss@example.com", new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc), 0, "Sample Boss", 3, null },
                { new Guid("22222222-2222-2222-2222-222222222222"), "client@example.com", new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc), 0, "Sample Client", 2, null },
                { new Guid("33333333-3333-3333-3333-333333333333"), "teammate@example.com", new DateTime(2026, 6, 27, 0, 0, 0, DateTimeKind.Utc), 0, "Sample Teammate", 1, null }
            });

        migrationBuilder.CreateIndex(
            name: "IX_ActionTasks_SourceMessageId",
            table: "ActionTasks",
            column: "SourceMessageId");

        migrationBuilder.CreateIndex(
            name: "IX_AnalysisResults_MessageId",
            table: "AnalysisResults",
            column: "MessageId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_AnalysisResults_Priority",
            table: "AnalysisResults",
            column: "Priority");

        migrationBuilder.CreateIndex(
            name: "IX_Contacts_Email",
            table: "Contacts",
            column: "Email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ExternalId",
            table: "Messages",
            column: "ExternalId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_Messages_ReceivedAt",
            table: "Messages",
            column: "ReceivedAt");

        migrationBuilder.CreateIndex(
            name: "IX_Messages_Source",
            table: "Messages",
            column: "Source");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ActionTasks");
        migrationBuilder.DropTable(name: "AnalysisResults");
        migrationBuilder.DropTable(name: "Contacts");
        migrationBuilder.DropTable(name: "Messages");
    }
}
