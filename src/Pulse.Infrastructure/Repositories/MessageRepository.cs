using Microsoft.EntityFrameworkCore;
using Pulse.Core.Enums;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Infrastructure.Repositories;

public class MessageRepository : IMessageRepository
{
    private readonly PulseDbContext dbContext;

    public MessageRepository(PulseDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<IReadOnlyList<Message>> GetUnprocessedAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Messages
            .Where(message => !message.IsProcessed)
            .OrderBy(message => message.ReceivedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(
        MessageSource source,
        string externalId,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Messages.AnyAsync(
            message => message.Source == source && message.ExternalId == externalId,
            cancellationToken);
    }

    public async Task AddAsync(Message message, CancellationToken cancellationToken = default)
    {
        await dbContext.Messages.AddAsync(message, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task MarkProcessedAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var message = await dbContext.Messages.FindAsync(new object?[] { id }, cancellationToken);
        if (message is null)
        {
            return;
        }

        message.IsProcessed = true;
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Message>> GetRecentWithAnalysisAsync(
        int count = 50,
        CancellationToken cancellationToken = default)
    {
        return await dbContext.Messages
            .Include(message => message.Analysis)
            .OrderByDescending(message => message.ReceivedAt)
            .Take(count)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountBySourceAsync(MessageSource source, CancellationToken cancellationToken = default)
    {
        return await dbContext.Messages.CountAsync(message => message.Source == source, cancellationToken);
    }
}
