using System.Collections.ObjectModel;
using DiskAnalyzer.Controls;
using DiskAnalyzer.Services;
using DiskAnalyzer.Utilities;

namespace DiskAnalyzer.ViewModels;

public sealed class MainViewModel : ViewModelBase
{
    private readonly IDiskScanService _scanService;
    private readonly ISystemInfoService _systemInfoService;
    private readonly IStorageProviderService _storageProviderService;
    private readonly DiskItemViewModelBuilder _itemBuilder = new();
    private readonly RadialGraphNodeBuilder _graphBuilder = new();

    private CancellationTokenSource? _scanCts;
    private DiskItemViewModel? _currentRoot;
    private DiskItemViewModel? _selectedItem;
    private RadialGraphNode? _graphRoot;
    private RadialGraphNode? _selectedGraphNode;
    private DriveInfoViewModel? _selectedDrive;
    private Dictionary<DiskItemViewModel, RadialGraphNode> _nodeMap = new();
    private string _statusText = "Ready to scan";
    private string _scanStatsText = "";
    private string _currentPath = "";
    private bool _isScanning;
    private bool _suppressSelectionSync;

    public MainViewModel(
        IDiskScanService scanService,
        ISystemInfoService systemInfoService,
        IStorageProviderService storageProviderService)
    {
        _scanService = scanService;
        _systemInfoService = systemInfoService;
        _storageProviderService = storageProviderService;

        ScanFolderCommand = new AsyncRelayCommand(_ => ScanFolderAsync(), _ => !IsScanning);
        ScanDriveCommand = new AsyncRelayCommand(_ => ScanSelectedDriveAsync(), _ => !IsScanning && SelectedDrive != null);
        CancelScanCommand = new RelayCommand(_ => CancelScan(), _ => IsScanning);
        NavigateUpCommand = new RelayCommand(_ => NavigateUp(), _ => CurrentRoot?.Parent != null);
        NavigateBreadcrumbCommand = new RelayCommand(param => NavigateBreadcrumb(param as BreadcrumbItemViewModel));
        NavigateToSelectedCommand = new RelayCommand(_ => NavigateToSelected(), _ => SelectedItem?.IsNavigable == true);
        NavigateToNodeCommand = new RelayCommand(param => NavigateToNode(param as RadialGraphNode));

        Drives = new ObservableCollection<DriveInfoViewModel>(
            _systemInfoService.GetDrives().Select(summary => new DriveInfoViewModel(summary)));

        SelectedDrive = Drives.FirstOrDefault();
    }

    public ObservableCollection<DriveInfoViewModel> Drives { get; }

    public ObservableCollection<DiskItemViewModel> VisibleItems { get; } = new();

    public ObservableCollection<BreadcrumbItemViewModel> Breadcrumbs { get; } = new();

    public DriveInfoViewModel? SelectedDrive
    {
        get => _selectedDrive;
        set
        {
            if (SetProperty(ref _selectedDrive, value))
                RaiseCommandStates();
        }
    }

    public DiskItemViewModel? CurrentRoot
    {
        get => _currentRoot;
        private set
        {
            if (SetProperty(ref _currentRoot, value))
            {
                UpdateBreadcrumbs();
                UpdateVisibleItems();
                UpdateCenterText();
                RaiseCommandStates();
            }
        }
    }

    public DiskItemViewModel? SelectedItem
    {
        get => _selectedItem;
        set
        {
            if (SetProperty(ref _selectedItem, value))
            {
                UpdateCenterText();
                SyncGraphSelection();
                RaiseCommandStates();
            }
        }
    }

    public RadialGraphNode? GraphRoot
    {
        get => _graphRoot;
        private set => SetProperty(ref _graphRoot, value);
    }

    public RadialGraphNode? SelectedGraphNode
    {
        get => _selectedGraphNode;
        set
        {
            if (SetProperty(ref _selectedGraphNode, value))
                SyncSelectedItem();
        }
    }

    public bool IsScanning
    {
        get => _isScanning;
        private set
        {
            if (SetProperty(ref _isScanning, value))
                RaiseCommandStates();
        }
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetProperty(ref _statusText, value);
    }

    public string ScanStatsText
    {
        get => _scanStatsText;
        private set => SetProperty(ref _scanStatsText, value);
    }

    public string CurrentPath
    {
        get => _currentPath;
        private set => SetProperty(ref _currentPath, value);
    }

    public string CenterValueText => SelectedItem?.SizeText ?? CurrentRoot?.SizeText ?? "0 B";

    public string CenterLabelText => SelectedItem?.Name ?? CurrentRoot?.Name ?? "No selection";

    public string SelectedPathText => SelectedItem?.FullPath ?? "";

    public AsyncRelayCommand ScanFolderCommand { get; }

    public AsyncRelayCommand ScanDriveCommand { get; }

    public RelayCommand CancelScanCommand { get; }

    public RelayCommand NavigateUpCommand { get; }

    public RelayCommand NavigateBreadcrumbCommand { get; }

    public RelayCommand NavigateToSelectedCommand { get; }

    public RelayCommand NavigateToNodeCommand { get; }

    private async Task ScanFolderAsync()
    {
        var path = await _storageProviderService.PickFolderAsync();
        if (!string.IsNullOrWhiteSpace(path))
            await ScanPathAsync(path);
    }

    private async Task ScanSelectedDriveAsync()
    {
        if (SelectedDrive == null)
            return;

        await ScanPathAsync(SelectedDrive.RootPath);
    }

    private async Task ScanPathAsync(string path)
    {
        CancelScan();
        _scanCts = new CancellationTokenSource();

        IsScanning = true;
        StatusText = $"Scanning {path}";
        ScanStatsText = "";
        CurrentPath = path;

        var progress = new Progress<ScanProgress>(UpdateScanProgress);

        try
        {
            var rootItem = await _scanService.ScanAsync(path, progress, _scanCts.Token);
            var rootViewModel = _itemBuilder.Build(rootItem);
            SetRoot(rootViewModel);
            StatusText = $"Scan complete: {rootViewModel.SizeText}";
        }
        catch (OperationCanceledException)
        {
            StatusText = "Scan canceled";
        }
        catch (Exception ex)
        {
            StatusText = $"Scan failed: {ex.Message}";
        }
        finally
        {
            IsScanning = false;
        }
    }

    private void UpdateScanProgress(ScanProgress progress)
    {
        CurrentPath = progress.CurrentPath;
        ScanStatsText = $"{progress.ItemsScanned:N0} items, {ByteSizeFormatter.Format(progress.BytesScanned)} scanned, {progress.SkippedItems:N0} skipped";
    }

    private void CancelScan()
    {
        _scanCts?.Cancel();
        _scanCts = null;
    }

    private void SetRoot(DiskItemViewModel root)
    {
        GraphRoot = _graphBuilder.Build(root, out _nodeMap);
        _suppressSelectionSync = true;
        CurrentRoot = root;
        SelectedItem = root;
        SelectedGraphNode = _nodeMap.TryGetValue(root, out var node) ? node : null;
        _suppressSelectionSync = false;
    }

    private void NavigateUp()
    {
        if (CurrentRoot?.Parent != null)
        {
            SetRoot(CurrentRoot.Parent);
        }
    }

    private void NavigateBreadcrumb(BreadcrumbItemViewModel? crumb)
    {
        if (crumb != null)
            SetRoot(crumb.Item);
    }

    private void NavigateToSelected()
    {
        if (SelectedItem?.IsNavigable == true)
            SetRoot(SelectedItem);
    }

    private void NavigateToNode(RadialGraphNode? node)
    {
        if (node?.Tag is DiskItemViewModel item && item.IsNavigable)
            SetRoot(item);
    }

    private void UpdateVisibleItems()
    {
        VisibleItems.Clear();
        if (CurrentRoot == null)
            return;

        foreach (var child in CurrentRoot.Children.OrderByDescending(child => child.Size))
            VisibleItems.Add(child);
    }

    private void UpdateBreadcrumbs()
    {
        Breadcrumbs.Clear();
        if (CurrentRoot == null)
            return;

        var stack = new Stack<DiskItemViewModel>();
        var current = CurrentRoot;
        while (current != null)
        {
            stack.Push(current);
            current = current.Parent;
        }

        while (stack.Count > 0)
        {
            var item = stack.Pop();
            var isLast = stack.Count == 0;
            Breadcrumbs.Add(new BreadcrumbItemViewModel(item.Name, item, isLast));
        }
    }

    private void UpdateCenterText()
    {
        RaisePropertyChanged(nameof(CenterValueText));
        RaisePropertyChanged(nameof(CenterLabelText));
        RaisePropertyChanged(nameof(SelectedPathText));
    }

    private void SyncGraphSelection()
    {
        if (_suppressSelectionSync)
            return;

        if (SelectedItem != null && _nodeMap.TryGetValue(SelectedItem, out var node))
        {
            _suppressSelectionSync = true;
            SelectedGraphNode = node;
            _suppressSelectionSync = false;
        }
    }

    private void SyncSelectedItem()
    {
        if (_suppressSelectionSync)
            return;

        if (SelectedGraphNode?.Tag is DiskItemViewModel item)
        {
            _suppressSelectionSync = true;
            SelectedItem = item;
            _suppressSelectionSync = false;
        }
    }

    private void RaiseCommandStates()
    {
        ScanFolderCommand.RaiseCanExecuteChanged();
        ScanDriveCommand.RaiseCanExecuteChanged();
        CancelScanCommand.RaiseCanExecuteChanged();
        NavigateUpCommand.RaiseCanExecuteChanged();
        NavigateToSelectedCommand.RaiseCanExecuteChanged();
    }
}
