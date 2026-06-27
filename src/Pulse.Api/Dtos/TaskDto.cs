using Pulse.Core.Enums;
using Pulse.Core.Models;

namespace Pulse.Api.Dtos;

public record TaskDto(
    Guid Id,
    string Title,
    string? Description,
    Priority Priority,
    string? Deadline,
    bool IsCompleted,
    DateTime CreatedAt,
    MessageDto? SourceMessage)
{
    public static TaskDto FromTask(ActionTask task)
    {
        return new TaskDto(
            task.Id,
            task.Title,
            task.Description,
            task.Priority,
            task.Deadline,
            task.IsCompleted,
            task.CreatedAt,
            task.SourceMessage is null ? null : MessageDto.FromMessage(task.SourceMessage));
    }
}
