namespace DiskAnalyzer.ViewModels;

public sealed class BreadcrumbItemViewModel
{
    public BreadcrumbItemViewModel(string title, DiskItemViewModel item, bool isLast)
    {
        Title = title;
        Item = item;
        IsLast = isLast;
    }

    public string Title { get; }

    public DiskItemViewModel Item { get; }

    public bool IsLast { get; }

    public bool ShowSeparator => !IsLast;
}
