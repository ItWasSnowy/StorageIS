using System.ComponentModel.DataAnnotations;

namespace StorageIS.ViewModels.Documents;

public sealed class MovementCreateViewModel
{
    [Display(Name = "Склад")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите склад")]
    public int WarehouseId { get; set; }

    [Display(Name = "Товар")]
    [Range(1, int.MaxValue, ErrorMessage = "Выберите товар")]
    public int ItemId { get; set; }

    [Display(Name = "Количество")]
    [Range(1, int.MaxValue, ErrorMessage = "Количество должно быть больше 0")]
    public int Quantity { get; set; }

    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }
}
