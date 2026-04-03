namespace StorageIS.ViewModels.Reports;

public sealed class MovementsViewModel
{
    public MovementsFilterViewModel Filter { get; set; } = new();

    public MovementRowViewModel[] Rows { get; set; } = [];
}
