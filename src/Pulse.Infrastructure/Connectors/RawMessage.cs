using Pulse.Core.Enums;

namespace Pulse.Infrastructure.Connectors;

public record RawMessage(
    MessageSource Source,
    string ExternalId,
    string Subject,
    string Body,
    string SenderEmail,
    string SenderName,
    string ChannelOrThread,
    DateTime ReceivedAt);
