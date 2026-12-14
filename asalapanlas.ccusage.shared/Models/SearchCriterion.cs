namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>One advanced search row. Connector is ignored for the first row.</summary>
    public sealed record SearchCriterion(SearchField Field, SearchOperator Operator, string Value, SearchConnector Connector);
}
