using System.ComponentModel.DataAnnotations;

namespace StorageIS.Domain.Entities;

public sealed class Item
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите наименование")]
    [StringLength(200, ErrorMessage = "Наименование слишком длинное")]
    [Display(Name = "Наименование")]
    public string Name { get; set; } = string.Empty;

    [StringLength(50, ErrorMessage = "Код слишком длинный")]
    [Display(Name = "Артикул/Код")]
    public string? Sku { get; set; }

    [StringLength(20, ErrorMessage = "Ед. изм. слишком длинная")]
    [Display(Name = "Единица измерения")]
    public string Unit { get; set; } = "шт";

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;
}
