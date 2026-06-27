using Pulse.Core.Enums;
using Pulse.Core.Models;

namespace Pulse.Api.Dtos;

public record AnalysisResultDto(
    bool IsMentioned,
    bool IsActionRequired,
    bool IsFYI,
    bool IsWaitingForReply,
    bool HasRisk,
    string? Deadline,
    Priority Priority,
    MessageType MessageType,
    string Summary,
    string? SuggestedAction,
    float RelevanceScore)
{
    public static AnalysisResultDto FromAnalysisResult(AnalysisResult analysis)
    {
        return new AnalysisResultDto(
            analysis.IsMentioned,
            analysis.IsActionRequired,
            analysis.IsFYI,
            analysis.IsWaitingForReply,
            analysis.HasRisk,
            analysis.Deadline,
            analysis.Priority,
            analysis.MessageType,
            analysis.Summary,
            analysis.SuggestedAction,
            analysis.RelevanceScore);
    }
}
