using Microsoft.Win32;

namespace Asalapanlas.CcUsage.Wpf.Services;

/// <summary>
/// Switches between the light and dark palettes by replacing the first merged theme dictionary.
/// Follows the Windows app theme by default, until the user picks a theme manually.
/// </summary>
public sealed class ThemeService : IDisposable
{
    private const string LightSource = "Themes/Light.xaml";
    private const string DarkSource = "Themes/Dark.xaml";
    private const string PersonalizeKey = @"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize";

    private bool _followSystem = true;

    public ThemeService()
    {
        SystemEvents.UserPreferenceChanged += OnUserPreferenceChanged;
    }

    public event EventHandler? ThemeChanged;

    public bool IsDark { get; private set; }

    /// <summary>Applies the Windows app theme. Call once at startup.</summary>
    public void Initialize() => Apply(IsSystemDark());

    /// <summary>Called when the user toggles the theme. Stops following the Windows setting.</summary>
    public void SetUserChoice(bool dark)
    {
        _followSystem = false;
        Apply(dark);
    }

    public static bool IsSystemDark()
    {
        // AppsUseLightTheme = 0 means the Windows app theme is dark.
        using var key = Registry.CurrentUser.OpenSubKey(PersonalizeKey);
        return key?.GetValue("AppsUseLightTheme") is int value && value == 0;
    }

    public void Dispose() => SystemEvents.UserPreferenceChanged -= OnUserPreferenceChanged;

    private void OnUserPreferenceChanged(object sender, UserPreferenceChangedEventArgs e)
    {
        if (e.Category != UserPreferenceCategory.General || !_followSystem)
        {
            return;
        }

        System.Windows.Application.Current?.Dispatcher.BeginInvoke(() =>
        {
            if (_followSystem)
            {
                Apply(IsSystemDark());
            }
        });
    }

    private void Apply(bool dark)
    {
        IsDark = dark;
        var merged = System.Windows.Application.Current.Resources.MergedDictionaries;
        merged[0] = new System.Windows.ResourceDictionary { Source = new Uri(dark ? DarkSource : LightSource, UriKind.Relative) };
        ThemeChanged?.Invoke(this, EventArgs.Empty);
    }
}
