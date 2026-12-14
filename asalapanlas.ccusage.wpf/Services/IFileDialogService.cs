namespace Asalapanlas.CcUsage.Wpf.Services;

/// <summary>Abstraction over the file dialogs so the ViewModel does not depend on UI types.</summary>
public interface IFileDialogService
{
    string? PickSaveFile(string suggestedFileName, string? initialFolder);

    string? PickOpenFile();
}
