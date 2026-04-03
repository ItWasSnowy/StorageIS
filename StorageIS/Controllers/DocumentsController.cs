using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StorageIS.Domain.Entities;
using StorageIS.Domain.Enums;
using StorageIS.Infrastructure.Identity;
using StorageIS.Infrastructure.Persistence;
using StorageIS.ViewModels.Documents;

namespace StorageIS.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Employee)]
public sealed class DocumentsController : Controller
{
    private readonly AppDbContext _db;

    public DocumentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Receipt()
    {
        await FillLookupsAsync();
        return View(new MovementCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Receipt(MovementCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillLookupsAsync();
            return View(model);
        }

        var warehouse = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == model.WarehouseId);
        var item = await _db.Items.FirstOrDefaultAsync(x => x.Id == model.ItemId);

        if (warehouse is null)
        {
            ModelState.AddModelError(nameof(MovementCreateViewModel.WarehouseId), "Склад не найден");
        }

        if (item is null)
        {
            ModelState.AddModelError(nameof(MovementCreateViewModel.ItemId), "Товар не найден");
        }

        if (!ModelState.IsValid)
        {
            await FillLookupsAsync();
            return View(model);
        }

        _db.StockMovements.Add(new StockMovement
        {
            Type = StockMovementType.Receipt,
            WarehouseId = model.WarehouseId,
            ItemId = model.ItemId,
            Quantity = model.Quantity,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            OccurredAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Receipt));
    }

    [HttpGet]
    public async Task<IActionResult> Issue()
    {
        await FillLookupsAsync();
        return View(new MovementCreateViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Issue(MovementCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await FillLookupsAsync();
            return View(model);
        }

        var warehouse = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == model.WarehouseId);
        var item = await _db.Items.FirstOrDefaultAsync(x => x.Id == model.ItemId);

        if (warehouse is null)
        {
            ModelState.AddModelError(nameof(MovementCreateViewModel.WarehouseId), "Склад не найден");
        }

        if (item is null)
        {
            ModelState.AddModelError(nameof(MovementCreateViewModel.ItemId), "Товар не найден");
        }

        if (!ModelState.IsValid)
        {
            await FillLookupsAsync();
            return View(model);
        }

        _db.StockMovements.Add(new StockMovement
        {
            Type = StockMovementType.Issue,
            WarehouseId = model.WarehouseId,
            ItemId = model.ItemId,
            Quantity = model.Quantity,
            Comment = string.IsNullOrWhiteSpace(model.Comment) ? null : model.Comment.Trim(),
            OccurredAt = DateTime.UtcNow
        });

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Issue));
    }

    private async Task FillLookupsAsync()
    {
        var warehouses = await _db.Warehouses
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name })
            .ToListAsync();

        var items = await _db.Items
            .Where(x => x.IsActive)
            .OrderBy(x => x.Name)
            .Select(x => new { x.Id, x.Name })
            .ToListAsync();

        ViewBag.Warehouses = new SelectList(warehouses, "Id", "Name");
        ViewBag.Items = new SelectList(items, "Id", "Name");
    }
}
