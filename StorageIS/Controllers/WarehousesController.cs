using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StorageIS.Domain.Entities;
using StorageIS.Infrastructure.Identity;
using StorageIS.Infrastructure.Persistence;
using StorageIS.ViewModels.Warehouses;

namespace StorageIS.Controllers;

[Authorize(Roles = AppRoles.Admin)]
public sealed class WarehousesController : Controller
{
    private readonly AppDbContext _db;

    public WarehousesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _db.Warehouses
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(rows);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View(new WarehouseEditViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(WarehouseEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var exists = await _db.Warehouses.AnyAsync(x => x.Name == model.Name);
        if (exists)
        {
            ModelState.AddModelError(nameof(WarehouseEditViewModel.Name), "Склад с таким названием уже существует");
            return View(model);
        }

        _db.Warehouses.Add(new Warehouse
        {
            Name = model.Name.Trim(),
            Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim(),
            IsActive = model.IsActive
        });

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var entity = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        return View(new WarehouseEditViewModel
        {
            Id = entity.Id,
            Name = entity.Name,
            Description = entity.Description,
            IsActive = entity.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(WarehouseEditViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var entity = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == model.Id);
        if (entity is null)
        {
            return NotFound();
        }

        var exists = await _db.Warehouses.AnyAsync(x => x.Id != model.Id && x.Name == model.Name);
        if (exists)
        {
            ModelState.AddModelError(nameof(WarehouseEditViewModel.Name), "Склад с таким названием уже существует");
            return View(model);
        }

        entity.Name = model.Name.Trim();
        entity.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        entity.IsActive = model.IsActive;

        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var entity = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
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
        var entity = await _db.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return NotFound();
        }

        var used = await _db.StockMovements.AnyAsync(x => x.WarehouseId == id);
        if (used)
        {
            ModelState.AddModelError(string.Empty, "Нельзя удалить склад: по нему есть движения");
            return View("Delete", entity);
        }

        _db.Warehouses.Remove(entity);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
