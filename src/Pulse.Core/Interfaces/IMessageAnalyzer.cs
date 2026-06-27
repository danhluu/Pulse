using Pulse.Core.Models;

namespace Pulse.Core.Interfaces;

public interface IMessageAnalyzer
{
    Task<AnalysisResult> AnalyzeAsync(Message message, UserProfile userProfile, CancellationToken ct = default);
}
