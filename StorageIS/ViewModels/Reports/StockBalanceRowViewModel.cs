namespace StorageIS.ViewModels.Reports;

public sealed class StockBalanceRowViewModel
{
    public string Warehouse { get; set; } = string.Empty;

    public string Item { get; set; } = string.Empty;

    public string Unit { get; set; } = string.Empty;

    public decimal Balance { get; set; }
}
