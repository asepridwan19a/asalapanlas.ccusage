using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using Asalapanlas.CcUsage.Application.Errors;
using Asalapanlas.CcUsage.Application.Interfaces;
using Asalapanlas.CcUsage.Application.Services;
using Asalapanlas.CcUsage.Shared.Models;
using Asalapanlas.CcUsage.Wpf.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Asalapanlas.CcUsage.Wpf.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    private readonly IUsageScanService _scanService;
    private readonly IUsageReportService _reportService;
    private readonly ICcUsageConfigLoader _configLoader;
    private readonly IFileDialogService _dialogs;
    private readonly ThemeService _theme;
    private readonly string _defaultOutputFolder;
    private readonly string _configPath;
    private readonly List<DayGroupViewModel> _allDays = new();
    private CancellationTokenSource? _scanCts;
    private ScanOutcome? _lastOutcome;
    private IReadOnlyList<string> _modelGroups = [];
    private bool _suppressSearch;
    private bool _suppressRowRebuild;
    private DateOnly _sinceDate;
    private DateOnly _untilDate;

    public MainViewModel(
        IUsageScanService scanService,
        IUsageReportService reportService,
        ICcUsageConfigLoader configLoader,
        IFileDialogService dialogs,
        ThemeService theme,
        string configPath)
    {
        _scanService = scanService;
        _reportService = reportService;
        _configLoader = configLoader;
        _dialogs = dialogs;
        _theme = theme;
        _configPath = configPath;

        // Default date range: first day of the current month through today.
        var today = DateOnly.FromDateTime(DateTime.Now);
        _sinceDate = new DateOnly(today.Year, today.Month, 1);
        _untilDate = today;

        _defaultOutputFolder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        OutputFilePath = Path.Combine(_defaultOutputFolder, _reportService.BuildFileName(DateTime.Now));
        _theme.ThemeChanged += (_, _) => OnPropertyChanged(nameof(IsDarkTheme));
    }

    public ObservableCollection<DayGroupViewModel> Days { get; } = new();

    /// <summary>Flat list of visible rows (day, agent, model) for the results ListBox.</summary>
    public List<object> Rows { get; private set; } = new();

    /// <summary>Advanced search rows. Always has at least one row while advanced search is open.</summary>
    public ObservableCollection<SearchRowViewModel> AdvancedRows { get; } = new();

    public IReadOnlyList<SearchField> SearchFields { get; } = Enum.GetValues<SearchField>();

    public IReadOnlyList<SearchOperator> SearchOperators { get; } = Enum.GetValues<SearchOperator>();

    public IReadOnlyList<SearchConnector> SearchConnectors { get; } = Enum.GetValues<SearchConnector>();

    /// <summary>Bound to the theme toggle. True = dark palette.</summary>
    public bool IsDarkTheme
    {
        get => _theme.IsDark;
        set
        {
            if (_theme.IsDark == value)
            {
                return;
            }

            _theme.SetUserChoice(value);
            OnPropertyChanged();
        }
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ScanCommand))]
    [NotifyCanExecuteChangedFor(nameof(CancelCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetCommand))]
    [NotifyCanExecuteChangedFor(nameof(LoadPreviousCommand))]
    [NotifyCanExecuteChangedFor(nameof(BrowseOutputCommand))]
    [NotifyPropertyChangedFor(nameof(CanEditInputs))]
    private bool _isScanning;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ScanCommand))]
    private string _outputFilePath = string.Empty;

    [ObservableProperty]
    private string _status = "Ready";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasError))]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _progressText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasResults))]
    [NotifyPropertyChangedFor(nameof(ShowNoRows))]
    private bool _hasScanResult;

    [ObservableProperty]
    private string _sourceLabel = string.Empty;

    [ObservableProperty]
    private UsageSummary _summary = UsageSummary.Empty;

    [ObservableProperty]
    private string _scanDuration = "-";

    /// <summary>Simple search. Matches the text against every column.</summary>
    [ObservableProperty]
    private string _searchText = string.Empty;

    /// <summary>True when the advanced search rows are shown.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(AdvancedSearchButtonText))]
    private bool _isAdvancedOpen;

    public string AdvancedSearchButtonText => IsAdvancedOpen ? "Hide Advanced Search" : "Advanced Search";

    public DateOnly SinceDate
    {
        get => _sinceDate;
        set
        {
            if (SetProperty(ref _sinceDate, value))
            {
                ScanCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public DateOnly UntilDate
    {
        get => _untilDate;
        set
        {
            if (SetProperty(ref _untilDate, value))
            {
                ScanCommand.NotifyCanExecuteChanged();
            }
        }
    }

    public bool CanEditInputs => !IsScanning;

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public bool HasResults => HasScanResult;

    /// <summary>True only after a scan or load finished and no rows are visible under the current search.</summary>
    public bool ShowNoRows => HasScanResult && Days.Count == 0;

    partial void OnSearchTextChanged(string value) => ApplySearch();

    [RelayCommand]
    private void ToggleAdvancedSearch()
    {
        IsAdvancedOpen = !IsAdvancedOpen;
        if (IsAdvancedOpen && AdvancedRows.Count == 0)
        {
            AddAdvancedRow();
        }

        ApplySearch();
    }

    [RelayCommand]
    private void AddAdvancedRow()
    {
        var row = new SearchRowViewModel(SearchConnector.And);
        row.PropertyChanged += (_, _) => ApplySearch();
        AdvancedRows.Add(row);
        RefreshConnectorVisibility();
        ApplySearch();
    }

    [RelayCommand(CanExecute = nameof(CanRemoveAdvancedRow))]
    private void RemoveAdvancedRow()
    {
        if (AdvancedRows.Count <= 1)
        {
            return;
        }

        AdvancedRows.RemoveAt(AdvancedRows.Count - 1);
        RefreshConnectorVisibility();
        ApplySearch();
    }

    private bool CanRemoveAdvancedRow() => AdvancedRows.Count > 1;

    partial void OnIsAdvancedOpenChanged(bool value)
    {
        RemoveAdvancedRowCommand.NotifyCanExecuteChanged();
    }

    private void RefreshConnectorVisibility()
    {
        for (var i = 0; i < AdvancedRows.Count; i++)
        {
            AdvancedRows[i].ShowConnector = i > 0;
        }

        RemoveAdvancedRowCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(CanStartScan))]
    private async Task ScanAsync()
    {
        ErrorMessage = string.Empty;

        var rangeError = ValidateDateRange();
        if (rangeError is not null)
        {
            ErrorMessage = rangeError;
            return;
        }

        var outputFolder = Path.GetDirectoryName(OutputFilePath) ?? string.Empty;
        var outputError = _reportService.ValidateOutputFolder(outputFolder);
        if (outputError is not null)
        {
            ErrorMessage = outputError;
            return;
        }

        _scanCts = new CancellationTokenSource();
        IsScanning = true;
        Status = "Scanning...";
        ProgressText = "Starting...";
        var stopwatch = Stopwatch.StartNew();

        try
        {
            var settings = await LoadSettingsAsync(_scanCts.Token);
            _modelGroups = settings.ModelGroups;
            var request = new UsageScanRequest(SinceDate, UntilDate);
            var progress = new Progress<string>(text => ProgressText = text);

            var outcome = await _scanService.RunAsync(request, settings, progress, _scanCts.Token);
            stopwatch.Stop();

            // Save before showing: the file is written only after a successful scan.
            await _reportService.SaveAsync(outcome.RawJson, OutputFilePath, CancellationToken.None);

            ShowResult(outcome, $"Scanned: {SinceDate:yyyy-MM-dd} to {UntilDate:yyyy-MM-dd}", stopwatch.Elapsed);
            Status = $"Scan completed. Result saved to {OutputFilePath}";
        }
        catch (OperationCanceledException)
        {
            Status = "Scan cancelled.";
        }
        catch (Exception ex) when (ex is CcUsageException or InvalidDataException or IOException or UnauthorizedAccessException)
        {
            ErrorMessage = ex.Message;
            Status = "Scan failed.";
        }
        finally
        {
            stopwatch.Stop();
            _scanCts.Dispose();
            _scanCts = null;
            IsScanning = false;
            ProgressText = string.Empty;
        }
    }

    private bool CanStartScan() => !IsScanning && !string.IsNullOrWhiteSpace(OutputFilePath) && ValidateDateRange() is null;

    [RelayCommand(CanExecute = nameof(IsScanning))]
    private void Cancel() => _scanCts?.Cancel();

    [RelayCommand(CanExecute = nameof(CanEditInputs))]
    private void BrowseOutput()
    {
        var picked = _dialogs.PickSaveFile(Path.GetFileName(OutputFilePath), Path.GetDirectoryName(OutputFilePath));
        if (picked is not null)
        {
            OutputFilePath = picked;
            ErrorMessage = string.Empty;
        }
    }

    [RelayCommand(CanExecute = nameof(CanEditInputs))]
    private void Reset()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        _suppressSearch = true;
        SinceDate = new DateOnly(today.Year, today.Month, 1);
        UntilDate = today;
        SearchText = string.Empty;
        IsAdvancedOpen = false;
        AdvancedRows.Clear();
        _suppressSearch = false;

        OutputFilePath = Path.Combine(_defaultOutputFolder, _reportService.BuildFileName(DateTime.Now));
        ErrorMessage = string.Empty;
        Status = "Ready";
        ProgressText = string.Empty;
        ClearResults();
    }

    [RelayCommand(CanExecute = nameof(CanEditInputs))]
    private async Task LoadPreviousAsync()
    {
        var path = _dialogs.PickOpenFile();
        if (path is null)
        {
            return;
        }

        ErrorMessage = string.Empty;
        try
        {
            var outcome = await _reportService.LoadAsync(path, CancellationToken.None);
            _modelGroups = (await LoadSettingsAsync(CancellationToken.None)).ModelGroups;
            ShowResult(outcome, $"Loaded from previous result: {path}", null);
            Status = $"Loaded previous result from {path}";
        }
        catch (Exception ex) when (ex is InvalidDataException or IOException or UnauthorizedAccessException)
        {
            ErrorMessage = $"Could not load the file: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ExpandAll() => SetAllExpanded(true);

    [RelayCommand]
    private void CollapseAll() => SetAllExpanded(false);

    private async Task<CcUsageSettings> LoadSettingsAsync(CancellationToken cancellationToken)
    {
        var loaded = await _configLoader.LoadAsync(_configPath, cancellationToken);
        if (loaded.Warning is not null)
        {
            Status = loaded.Warning;
        }

        return loaded.Settings;
    }

    private string? ValidateDateRange()
    {
        if (SinceDate == default || UntilDate == default)
        {
            return "Both Start Date and End Date are required.";
        }

        return SinceDate > UntilDate ? "Start Date cannot be later than End Date." : null;
    }

    private void ShowResult(ScanOutcome outcome, string source, TimeSpan? duration)
    {
        _lastOutcome = outcome;
        SourceLabel = source;
        ScanDuration = duration is { } d ? $"{d.TotalSeconds:0.0} s" : "-";
        HasScanResult = true;

        BuildDays(outcome.Report);
        ApplySearch();
    }

    private void BuildDays(UsageReport report)
    {
        _allDays.Clear();
        foreach (var day in report.Daily ?? [])
        {
            var group = new DayGroupViewModel(day);
            group.ExpandedChanged += OnExpandedChanged;
            _allDays.Add(group);
        }
    }

    private UsageSearchQuery CurrentQuery()
    {
        var criteria = AdvancedRows.Select(r => r.ToCriterion()).ToList();
        return new UsageSearchQuery(SearchText ?? string.Empty, IsAdvancedOpen ? criteria : []);
    }

    /// <summary>Rebuilds the visible tree from the full data. Day objects are reused, so their expanded state is kept.</summary>
    private void ApplySearch()
    {
        if (_lastOutcome is null || _suppressSearch)
        {
            return;
        }

        var query = CurrentQuery();
        var visible = new List<FilteredDay>();

        Days.Clear();
        foreach (var group in _allDays)
        {
            var (filteredDay, _) = SearchTree.Filter(group.Source, query);
            if (filteredDay is null)
            {
                continue;
            }

            group.Refresh(filteredDay, _modelGroups);
            visible.Add(filteredDay);
            Days.Add(group);
        }

        Summary = UsageSummaryCalculator.Calculate(visible);
        OnPropertyChanged(nameof(ShowNoRows));
        RebuildRows();
    }

    // Changes many days at once, so the row list is rebuilt a single time at the end.
    private void SetAllExpanded(bool expanded)
    {
        _suppressRowRebuild = true;
        try
        {
            foreach (var day in Days)
            {
                day.IsExpanded = expanded;
                foreach (var agent in day.Agents)
                {
                    agent.IsExpanded = expanded;
                }
            }
        }
        finally
        {
            _suppressRowRebuild = false;
        }

        RebuildRows();
    }

    private void OnExpandedChanged(object? sender, EventArgs e)
    {
        if (!_suppressRowRebuild)
        {
            RebuildRows();
        }
    }

    private void RebuildRows()
    {
        var rows = new List<object>();
        foreach (var day in Days)
        {
            rows.Add(day);
            if (!day.IsExpanded)
            {
                continue;
            }

            foreach (var agent in day.Agents)
            {
                rows.Add(agent);
                if (agent.IsExpanded)
                {
                    rows.AddRange(agent.Models);
                }
            }
        }

        Rows = rows;
        OnPropertyChanged(nameof(Rows));
    }

    private void ClearResults()
    {
        _lastOutcome = null;
        _allDays.Clear();
        Days.Clear();
        HasScanResult = false;
        SourceLabel = string.Empty;
        Summary = UsageSummary.Empty;
        ScanDuration = "-";
        RebuildRows();
    }
}
