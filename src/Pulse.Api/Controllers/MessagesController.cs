using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Pulse.Api.Dtos;
using Pulse.Api.Hubs;
using Pulse.Core.Enums;
using Pulse.Core.Models;
using Pulse.Infrastructure.Data;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/messages")]
public class MessagesController : ControllerBase
{
    private readonly PulseDbContext dbContext;
    private readonly IHubContext<PulseHub> hubContext;

    public MessagesController(PulseDbContext dbContext, IHubContext<PulseHub> hubContext)
    {
        this.dbContext = dbContext;
        this.hubContext = hubContext;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<MessageDto>>> GetMessages(CancellationToken cancellationToken)
    {
        var messages = await dbContext.Messages
            .Include(message => message.Analysis)
            .OrderByDescending(message => message.ReceivedAt)
            .Take(100)
            .ToListAsync(cancellationToken);

        return Ok(messages.Select(MessageDto.FromMessage).ToList());
    }

    [HttpPost("test")]
    public async Task<ActionResult<MessageDto>> CreateTestMessage(CancellationToken cancellationToken)
    {
        var message = new Message
        {
            Id = Guid.NewGuid(),
            Source = MessageSource.Slack,
            ExternalId = $"test-{Guid.NewGuid():N}",
            Subject = "Realtime test message",
            Body = "This is a test message sent from Swagger to verify SignalR updates across browser tabs.",
            SenderEmail = "demo@pulse.local",
            SenderName = "Pulse Demo",
            ChannelOrThread = "#demo",
            ReceivedAt = DateTime.UtcNow,
            IsProcessed = false
        };

        dbContext.Messages.Add(message);
        await dbContext.SaveChangesAsync(cancellationToken);

        var dto = MessageDto.FromMessage(message);
        await hubContext.Clients.Group("updates").SendAsync("NewMessage", dto, cancellationToken);
        await hubContext.Clients.Group("updates").SendAsync("new_message", dto, cancellationToken);

        return Ok(dto);
    }
}
