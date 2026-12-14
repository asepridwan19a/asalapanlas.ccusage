using Asalapanlas.CcUsage.Shared.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

/// <summary>One row of the advanced search: field, operator, value, and the connector to the row above.</summary>
public sealed partial class SearchRowViewModel : ObservableObject
{
    [ObservableProperty]
    private SearchField _field = SearchField.Agent;

    [ObservableProperty]
    private SearchOperator _operator = SearchOperator.Include;

    [ObservableProperty]
    private string _value = string.Empty;

    [ObservableProperty]
    private SearchConnector _connector = SearchConnector.And;

    /// <summary>Shown only for the second and later rows. The first row has no connector.</summary>
    [ObservableProperty]
    private bool _showConnector;

    public SearchRowViewModel(SearchConnector connector)
    {
        _connector = connector;
    }

    public SearchCriterion ToCriterion() => new(Field, Operator, Value, Connector);
}
