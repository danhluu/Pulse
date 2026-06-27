using Microsoft.EntityFrameworkCore;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Infrastructure.Repositories;

public class AppStateRepository : IAppStateRepository
{
    private readonly PulseDbContext dbContext;

    public AppStateRepository(PulseDbContext dbContext)
    {
        this.dbContext = dbContext;
    }

    public async Task<string?> GetAsync(string key, CancellationToken cancellationToken = default)
    {
        return await dbContext.AppStates
            .Where(state => state.Key == key)
            .Select(state => state.Value)
            .SingleOrDefaultAsync(cancellationToken);
    }

    public async Task SetAsync(string key, string value, CancellationToken cancellationToken = default)
    {
        var state = await dbContext.AppStates.FindAsync(new object?[] { key }, cancellationToken);
        if (state is null)
        {
            state = new AppState { Key = key, Value = value };
            await dbContext.AppStates.AddAsync(state, cancellationToken);
        }
        else
        {
            state.Value = value;
            state.UpdatedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
