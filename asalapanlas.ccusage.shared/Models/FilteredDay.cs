namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>One visible agent under a day, with the model rows that passed the filters.</summary>
    public sealed record FilteredAgent(string Agent, AgentBreakdown? Source, IReadOnlyList<ModelBreakdown> Models);

    /// <summary>A daily record with its visible agent groups. The source record is never modified.</summary>
    public sealed record FilteredDay(DailyUsage Day, IReadOnlyList<FilteredAgent> Agents);
}
