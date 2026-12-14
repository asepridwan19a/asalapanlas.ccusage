namespace Asalapanlas.CcUsage.Shared.Models
{
    /// <summary>Comparison for one advanced search row. Include and Exclude match text; the others compare values.</summary>
    public enum SearchOperator
    {
        Include,
        Exclude,
        LessThan,
        LessThanOrEqual,
        GreaterThan,
        GreaterThanOrEqual,
        Equal
    }
}
