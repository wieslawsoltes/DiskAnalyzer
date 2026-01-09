using Avalonia.Controls;
using DiskAnalyzer.Services;
using DiskAnalyzer.ViewModels;

namespace DiskAnalyzer.Views;

public sealed partial class MainWindow : Window
{
    private readonly StorageProviderService _storageProviderService = new();

    public MainWindow()
    {
        InitializeComponent();

        var scanService = new DiskScanService();
        var systemInfoService = new SystemInfoService();
        var viewModel = new MainViewModel(scanService, systemInfoService, _storageProviderService);

        DataContext = viewModel;

        Opened += (_, _) => _storageProviderService.SetStorageProvider(StorageProvider);
    }
}
