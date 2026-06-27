using Pulse.Core.Models;
using Pulse.Core.Enums;

namespace Pulse.Infrastructure.Repositories;

public interface IMessageRepository
{
    Task<IReadOnlyList<Message>> GetUnprocessedAsync(CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(MessageSource source, string externalId, CancellationToken cancellationToken = default);
    Task AddAsync(Message message, CancellationToken cancellationToken = default);
    Task MarkProcessedAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Message>> GetRecentWithAnalysisAsync(int count = 50, CancellationToken cancellationToken = default);
    Task<int> CountBySourceAsync(MessageSource source, CancellationToken cancellationToken = default);
}
