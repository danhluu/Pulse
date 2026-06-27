using Microsoft.AspNetCore.SignalR;

namespace Pulse.Api.Hubs;

public class PulseHub : Hub
{
    public Task SubscribeToUpdates()
    {
        return Groups.AddToGroupAsync(Context.ConnectionId, "updates");
    }
}
