using Avalonia.Platform.Storage;

namespace DiskAnalyzer.Services;

public sealed class StorageProviderService : IStorageProviderService
{
    private IStorageProvider? _storageProvider;

    public void SetStorageProvider(IStorageProvider? storageProvider)
    {
        _storageProvider = storageProvider;
    }

    public async Task<string?> PickFolderAsync()
    {
        var provider = _storageProvider;
        if (provider == null)
            return null;

        var folders = await provider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Scan Folder",
            AllowMultiple = false
        });

        return folders.Count > 0 ? folders[0].Path.LocalPath : null;
    }
}
