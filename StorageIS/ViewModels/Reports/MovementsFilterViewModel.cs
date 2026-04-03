using System.ComponentModel.DataAnnotations;

namespace StorageIS.ViewModels.Reports;

public sealed class MovementsFilterViewModel
{
    [Display(Name = "Дата с")]
    [DataType(DataType.Date)]
    public DateTime? From { get; set; }

    [Display(Name = "Дата по")]
    [DataType(DataType.Date)]
    public DateTime? To { get; set; }
}
