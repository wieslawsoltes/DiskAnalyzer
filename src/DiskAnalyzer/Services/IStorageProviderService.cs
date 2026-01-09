using Avalonia.Platform.Storage;

namespace DiskAnalyzer.Services;

public interface IStorageProviderService
{
    void SetStorageProvider(IStorageProvider? storageProvider);

    Task<string?> PickFolderAsync();
}
