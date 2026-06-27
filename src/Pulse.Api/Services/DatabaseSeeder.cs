using Microsoft.EntityFrameworkCore;
using Pulse.Core.Enums;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Api.Services;

public class DatabaseSeeder
{
    private readonly PulseDbContext dbContext;
    private readonly ILogger<DatabaseSeeder> logger;

    public DatabaseSeeder(PulseDbContext dbContext, ILogger<DatabaseSeeder> logger)
    {
        this.dbContext = dbContext;
        this.logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (dbContext.Database.IsRelational())
        {
            await dbContext.Database.MigrateAsync(cancellationToken);
        }
        else
        {
            await dbContext.Database.EnsureCreatedAsync(cancellationToken);
        }

        if (await dbContext.Messages.AnyAsync(message => message.ExternalId.StartsWith("demo-"), cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        var messages = new List<Message>
        {
            CreateMessage("demo-gmail-001", MessageSource.Gmail, "Nguyen Van A", "boss@pulse.local", "Q3 launch decision needed", "Please review the launch recommendation and send your decision by tomorrow afternoon. The client is waiting for our confirmation.", "Q3 Launch", now.AddMinutes(-8), Priority.Critical, MessageType.ActionRequired, true, false, true, true, true, "tomorrow afternoon", "Nguyen Van A needs a launch decision by tomorrow afternoon. This is critical because the client is waiting for confirmation.", "Review the recommendation and reply with approve or reject."),
            CreateMessage("demo-slack-002", MessageSource.Slack, "Client B", "clientb@client.local", "Contract redlines", "Can you confirm whether the legal redlines are acceptable today? We need your response before the procurement call.", "#client-b", now.AddMinutes(-22), Priority.High, MessageType.WaitingForReply, true, false, true, true, true, "today", "Client B is waiting for confirmation on legal redlines before procurement. A delayed reply may block the call.", "Confirm with legal and reply to Client B today."),
            CreateMessage("demo-gmail-003", MessageSource.Gmail, "Teammate C", "teammatec@pulse.local", "Updated roadmap notes", "FYI, I updated the roadmap notes with the new platform milestones. No action needed from you right now.", "Roadmap", now.AddHours(-1), Priority.Low, MessageType.FYI, false, true, false, false, false, null, "Teammate C shared updated roadmap notes for awareness. No action is needed right now.", null),
            CreateMessage("demo-slack-004", MessageSource.Slack, "Build Bot", "buildbot@pulse.local", "Nightly build summary", "FYI nightly build passed. Coverage increased by 1.4% and no flaky tests were detected.", "#engineering", now.AddHours(-2), Priority.Low, MessageType.FYI, false, true, false, false, false, null, "The nightly build passed and coverage improved. This is informational only.", null),
            CreateMessage("demo-gmail-005", MessageSource.Gmail, "Operations", "ops@pulse.local", "Office network maintenance", "FYI the office network will be unavailable Saturday from 8 AM to 10 AM for maintenance.", "Facilities", now.AddHours(-3), Priority.Low, MessageType.FYI, false, true, false, false, false, "Saturday 8 AM to 10 AM", "Operations announced planned office network maintenance. No direct action is required.", null),
            CreateMessage("demo-slack-006", MessageSource.Slack, "Nguyen Van A", "boss@pulse.local", "Need your view on hiring plan", "When you have a moment, please reply with your view on the backend hiring plan before our leadership sync.", "#leadership", now.AddHours(-4), Priority.Medium, MessageType.WaitingForReply, true, false, true, true, false, "before leadership sync", "Nguyen Van A is waiting for your input on the backend hiring plan. You should reply before the leadership sync.", "Send a concise recommendation on the hiring plan."),
            CreateMessage("demo-gmail-007", MessageSource.Gmail, "Finance", "finance@pulse.local", "Invoice approval request", "Please approve the attached vendor invoice so payment can be released this week.", "Finance", now.AddHours(-6), Priority.Medium, MessageType.ActionRequired, true, false, true, false, false, "this week", "Finance needs vendor invoice approval for payment release this week.", "Review and approve the vendor invoice."),
            CreateMessage("demo-slack-008", MessageSource.Slack, "Design Team", "design@pulse.local", "Prototype review link", "Sharing the latest prototype link for context. Feedback is welcome but not required for this iteration.", "#design", now.AddHours(-8), Priority.Low, MessageType.MentionOnly, true, false, false, false, false, null, "Design shared a prototype link for context. Feedback is optional.", null),
            CreateMessage("demo-gmail-009", MessageSource.Gmail, "Security", "security@pulse.local", "Password rotation reminder", "Reminder that service account passwords rotate next Friday. Owners should verify their runbooks.", "Security", now.AddDays(-1), Priority.Medium, MessageType.Deadline, false, false, false, false, true, "next Friday", "Security reminded teams about service account password rotation next Friday. Owners should verify runbooks.", "Check whether you own any affected service account runbooks."),
            CreateMessage("demo-slack-010", MessageSource.Slack, "People Ops", "peopleops@pulse.local", "Team lunch poll", "Vote for next week's team lunch location if you have a preference.", "#general", now.AddDays(-2), Priority.Low, MessageType.Unknown, false, false, false, false, false, "next week", "People Ops shared an optional team lunch poll. It is low priority.", null)
        };

        dbContext.Messages.AddRange(messages);
        dbContext.ActionTasks.AddRange(
            new ActionTask { Id = Guid.NewGuid(), SourceMessageId = messages[0].Id, Title = "Decide on Q3 launch recommendation", Description = "Reply to Nguyen Van A with the launch decision.", Priority = Priority.Critical, Deadline = now.AddDays(-3).ToString("O"), IsCompleted = false, CreatedAt = now.AddDays(-5) },
            new ActionTask { Id = Guid.NewGuid(), SourceMessageId = messages[1].Id, Title = "Confirm contract redlines", Description = "Check legal status and respond to Client B.", Priority = Priority.High, Deadline = DateTime.Today.AddHours(17).ToUniversalTime().ToString("O"), IsCompleted = false, CreatedAt = now.AddHours(-2) },
            new ActionTask { Id = Guid.NewGuid(), SourceMessageId = messages[6].Id, Title = "Approve vendor invoice", Description = "Review and approve the finance invoice.", Priority = Priority.Medium, Deadline = now.AddDays(5).ToString("O"), IsCompleted = false, CreatedAt = now.AddHours(-6) });

        await UpsertContactAsync("boss@pulse.local", "Nguyen Van A", ContactRole.Boss, 2, now.AddMinutes(-8), cancellationToken);
        await UpsertContactAsync("clientb@client.local", "Client B", ContactRole.Client, 1, now.AddMinutes(-22), cancellationToken);
        await UpsertContactAsync("teammatec@pulse.local", "Teammate C", ContactRole.Teammate, 1, now.AddHours(-1), cancellationToken);

        await dbContext.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded demo database with {MessageCount} messages.", messages.Count);
    }

    private static Message CreateMessage(string externalId, MessageSource source, string senderName, string senderEmail, string subject, string body, string channelOrThread, DateTime receivedAt, Priority priority, MessageType messageType, bool isMentioned, bool isFYI, bool isActionRequired, bool isWaitingForReply, bool hasRisk, string? deadline, string summary, string? suggestedAction)
    {
        var message = new Message
        {
            Id = Guid.NewGuid(),
            Source = source,
            ExternalId = externalId,
            Subject = subject,
            Body = body,
            SenderName = senderName,
            SenderEmail = senderEmail,
            ChannelOrThread = channelOrThread,
            ReceivedAt = receivedAt,
            IsProcessed = true,
            CreatedAt = receivedAt
        };

        message.Analysis = new AnalysisResult
        {
            Id = Guid.NewGuid(),
            MessageId = message.Id,
            IsMentioned = isMentioned,
            IsActionRequired = isActionRequired,
            IsFYI = isFYI,
            IsWaitingForReply = isWaitingForReply,
            HasRisk = hasRisk,
            Deadline = deadline,
            Priority = priority,
            MessageType = messageType,
            Summary = summary,
            SuggestedAction = suggestedAction,
            RelevanceScore = priority == Priority.Critical ? 0.98f : priority == Priority.High ? 0.82f : priority == Priority.Medium ? 0.58f : 0.25f,
            AnalyzedAt = DateTime.UtcNow,
            Message = message
        };

        return message;
    }

    private async Task UpsertContactAsync(string email, string name, ContactRole role, int messageCount, DateTime lastContactAt, CancellationToken cancellationToken)
    {
        var contact = await dbContext.Contacts.FirstOrDefaultAsync(item => item.Email == email, cancellationToken);
        if (contact is null)
        {
            dbContext.Contacts.Add(new Contact { Id = Guid.NewGuid(), Email = email, Name = name, Role = role, MessageCount = messageCount, LastContactAt = lastContactAt });
            return;
        }

        contact.Name = name;
        contact.Role = role;
        contact.MessageCount = messageCount;
        contact.LastContactAt = lastContactAt;
    }
}
