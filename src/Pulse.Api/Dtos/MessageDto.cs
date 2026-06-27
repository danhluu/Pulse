using Pulse.Core.Enums;
using Pulse.Core.Models;

namespace Pulse.Api.Dtos;

public record MessageDto(
    Guid Id,
    MessageSource Source,
    string Subject,
    string Body,
    string SenderEmail,
    string SenderName,
    string ChannelOrThread,
    DateTime ReceivedAt,
    bool IsProcessed,
    AnalysisResultDto? Analysis)
{
    public static MessageDto FromMessage(Message message)
    {
        return new MessageDto(
            message.Id,
            message.Source,
            message.Subject,
            message.Body,
            message.SenderEmail,
            message.SenderName,
            message.ChannelOrThread,
            message.ReceivedAt,
            message.IsProcessed,
            message.Analysis is null ? null : AnalysisResultDto.FromAnalysisResult(message.Analysis));
    }
}
