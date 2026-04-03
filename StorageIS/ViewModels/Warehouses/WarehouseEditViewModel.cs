using System.ComponentModel.DataAnnotations;

namespace StorageIS.ViewModels.Warehouses;

public sealed class WarehouseEditViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Введите название")]
    [StringLength(200, ErrorMessage = "Название слишком длинное")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Слишком длинное описание")]
    [Display(Name = "Описание")]
    public string? Description { get; set; }

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;
}
