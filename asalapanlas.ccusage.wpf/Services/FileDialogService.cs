using System.IO;
using Microsoft.Win32;

namespace Asalapanlas.CcUsage.Wpf.Services;

/// <summary>Standard WPF file dialogs for the JSON output and the saved result to load.</summary>
public sealed class FileDialogService : IFileDialogService
{
    public string? PickSaveFile(string suggestedFileName, string? initialFolder)
    {
        var dialog = new SaveFileDialog
        {
            Title = "Choose where to save the JSON result",
            FileName = suggestedFileName,
            DefaultExt = ".json",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            InitialDirectory = initialFolder is { Length: > 0 } && Directory.Exists(initialFolder) ? initialFolder : null,
            OverwritePrompt = true
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }

    public string? PickOpenFile()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Open a previous ccusage result",
            DefaultExt = ".json",
            Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*",
            CheckFileExists = true
        };

        return dialog.ShowDialog() == true ? dialog.FileName : null;
    }
}
