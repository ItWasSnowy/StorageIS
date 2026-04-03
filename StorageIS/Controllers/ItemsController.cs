using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageIS.Domain.Entities;
using StorageIS.Infrastructure.Identity;
using StorageIS.Infrastructure.Persistence;
using StorageIS.ViewModels.Items;

namespace StorageIS.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class ItemsController : Controller
{
    private readonly AppDbContext _db;

    public ItemsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _db.Items
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(rows);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new ItemEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(ItemEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var entity = new Item
        {
            Name = model.Name.Trim(),
            Sku = string.IsNullOrWhiteSpace(model.Sku) ? null : model.Sku.Trim(),
            Unit = model.Unit.Trim(),
            IsActive = model.IsActive
        };

        _db.Items.Add(entity);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _db.Items.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new ItemEditViewModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Sku = entity.Sku,
            Unit = entity.Unit,
            IsActive = entity.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(ItemEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var entity = await _db.Items.FirstOrDefaultAsync(x => x.Id == model.Id);
        if (entity is null)
        {
            return NotFound();
        }

        entity.Name = model.Name.Trim();
        entity.Sku = string.IsNullOrWhiteSpace(model.Sku) ? null : model.Sku.Trim();
        entity.Unit = model.Unit.Trim();
        entity.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Items.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var entity = await _db.Items.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        var used = await _db.StockMovements.AnyAsync(x => x.ItemId == id);
        if (used)
        {
            ModelState.AddModelError(string.Empty, "Нельзя удалить товар: по нему есть движения");
            return View("Delete", entity);
        }

        _db.Items.Remove(entity);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
