using System.ComponentModel.DataAnnotations;
using StorageIS.Domain.Enums;

namespace StorageIS.Domain.Entities;

public sealed class StockMovement
{
    public long Id { get; set; }

    [Display(Name = "Дата")]
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    [Display(Name = "Тип")]
    public StockMovementType Type { get; set; }

    [Display(Name = "Склад")]
    public int WarehouseId { get; set; }

    public Warehouse? Warehouse { get; set; }

    [Display(Name = "Товар")]
    public int ItemId { get; set; }

    public Item? Item { get; set; }

    [Range(0.0001, 999999999, ErrorMessage = "Количество должно быть больше 0")]
    [Display(Name = "Количество")]
    public decimal Quantity { get; set; }

    [StringLength(500, ErrorMessage = "Комментарий слишком длинный")]
    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }
}
