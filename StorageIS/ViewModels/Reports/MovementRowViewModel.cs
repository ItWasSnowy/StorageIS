namespace StorageIS.ViewModels.Reports;

public sealed class MovementRowViewModel
{
    public DateTime OccurredAtLocal { get; set; }

    public string Type { get; set; } = string.Empty;

    public string Warehouse { get; set; } = string.Empty;

    public string Item { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public string? Comment { get; set; }
}
