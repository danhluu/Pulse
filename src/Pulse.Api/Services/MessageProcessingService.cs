using System.Threading.Channels;
using Microsoft.AspNetCore.SignalR;
using Pulse.Api.Dtos;
using Pulse.Api.Hubs;
using Pulse.Core.Models;
using Pulse.Infrastructure.Connectors;
using Pulse.Infrastructure.Repositories;

namespace Pulse.Api.Services;

public class MessageProcessingService : BackgroundService
{
    private readonly Channel<RawMessage> rawMessageChannel;
    private readonly Channel<Guid> aiAnalysisChannel;
    private readonly IServiceScopeFactory scopeFactory;
    private readonly IHubContext<PulseHub> hubContext;
    private readonly ILogger<MessageProcessingService> logger;

    public MessageProcessingService(
        Channel<RawMessage> rawMessageChannel,
        Channel<Guid> aiAnalysisChannel,
        IServiceScopeFactory scopeFactory,
        IHubContext<PulseHub> hubContext,
        ILogger<MessageProcessingService> logger)
    {
        this.rawMessageChannel = rawMessageChannel;
        this.aiAnalysisChannel = aiAnalysisChannel;
        this.scopeFactory = scopeFactory;
        this.hubContext = hubContext;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var rawMessage in rawMessageChannel.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await ProcessAsync(rawMessage, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to process raw message {Source}:{ExternalId}.", rawMessage.Source, rawMessage.ExternalId);
            }
        }
    }

    private async Task ProcessAsync(RawMessage rawMessage, CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var messageRepository = scope.ServiceProvider.GetRequiredService<IMessageRepository>();

        if (await messageRepository.ExistsAsync(rawMessage.Source, rawMessage.ExternalId, cancellationToken))
        {
            return;
        }

        var message = new Message
        {
            Id = Guid.NewGuid(),
            Source = rawMessage.Source,
            ExternalId = rawMessage.ExternalId,
            Subject = rawMessage.Subject,
            Body = rawMessage.Body,
            SenderEmail = rawMessage.SenderEmail,
            SenderName = rawMessage.SenderName,
            ChannelOrThread = rawMessage.ChannelOrThread,
            ReceivedAt = rawMessage.ReceivedAt,
            IsProcessed = false
        };

        await messageRepository.AddAsync(message, cancellationToken);
        await aiAnalysisChannel.Writer.WriteAsync(message.Id, cancellationToken);
        await hubContext.Clients.Group("updates").SendAsync("new_message", MessageDto.FromMessage(message), cancellationToken);
    }
}
