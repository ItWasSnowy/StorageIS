using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ClosedXML.Excel;
using StorageIS.Domain.Enums;
using StorageIS.Infrastructure.Identity;
using StorageIS.Infrastructure.Persistence;
using StorageIS.ViewModels.Reports;

namespace StorageIS.Controllers;

[Authorize(Roles = AppRoles.Admin + "," + AppRoles.Manager)]
public sealed class ReportsController : Controller
{
    private readonly AppDbContext _db;

    public ReportsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> StockBalances()
    {
        var rows = await _db.StockMovements
            .AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.Item)
            .GroupBy(x => new { x.WarehouseId, x.ItemId, Warehouse = x.Warehouse!.Name, Item = x.Item!.Name, Unit = x.Item!.Unit })
            .Select(g => new StockBalanceRowViewModel
            {
                Warehouse = g.Key.Warehouse,
                Item = g.Key.Item,
                Unit = g.Key.Unit,
                Balance = g.Sum(x => x.Type == StockMovementType.Receipt ? x.Quantity : -x.Quantity)
            })
            .Where(x => x.Balance != 0)
            .OrderBy(x => x.Warehouse)
            .ThenBy(x => x.Item)
            .ToListAsync();

        return View(new StockBalancesViewModel { Rows = rows.ToArray() });
    }

    [HttpGet]
    public async Task<IActionResult> StockBalancesExcel()
    {
        var vm = await BuildStockBalancesAsync();

        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Остатки");

        ws.Cell(1, 1).Value = "Склад";
        ws.Cell(1, 2).Value = "Товар";
        ws.Cell(1, 3).Value = "Ед. изм.";
        ws.Cell(1, 4).Value = "Остаток";
        ws.Range(1, 1, 1, 4).Style.Font.Bold = true;

        for (var i = 0; i < vm.Rows.Length; i++)
        {
            var r = i + 2;
            ws.Cell(r, 1).Value = vm.Rows[i].Warehouse;
            ws.Cell(r, 2).Value = vm.Rows[i].Item;
            ws.Cell(r, 3).Value = vm.Rows[i].Unit;
            ws.Cell(r, 4).Value = vm.Rows[i].Balance;
        }

        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();

        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Остатки.xlsx");
    }

    [HttpGet]
    public async Task<IActionResult> Movements([FromQuery] MovementsFilterViewModel filter)
    {
        var vm = await BuildMovementsAsync(filter.From, filter.To);
        vm.Filter = filter;
        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> MovementsExcel([FromQuery] MovementsFilterViewModel filter)
    {
        var vm = await BuildMovementsAsync(filter.From, filter.To);

        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet("Движение");

        ws.Cell(1, 1).Value = "Дата";
        ws.Cell(1, 2).Value = "Тип";
        ws.Cell(1, 3).Value = "Склад";
        ws.Cell(1, 4).Value = "Товар";
        ws.Cell(1, 5).Value = "Ед. изм.";
        ws.Cell(1, 6).Value = "Количество";
        ws.Cell(1, 7).Value = "Комментарий";
        ws.Range(1, 1, 1, 7).Style.Font.Bold = true;

        for (var i = 0; i < vm.Rows.Length; i++)
        {
            var r = i + 2;
            ws.Cell(r, 1).Value = vm.Rows[i].OccurredAtLocal;
            ws.Cell(r, 1).Style.DateFormat.Format = "dd.MM.yyyy HH:mm";
            ws.Cell(r, 2).Value = vm.Rows[i].Type;
            ws.Cell(r, 3).Value = vm.Rows[i].Warehouse;
            ws.Cell(r, 4).Value = vm.Rows[i].Item;
            ws.Cell(r, 5).Value = vm.Rows[i].Unit;
            ws.Cell(r, 6).Value = vm.Rows[i].Quantity;
            ws.Cell(r, 7).Value = vm.Rows[i].Comment;
        }

        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        var bytes = ms.ToArray();

        return File(bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Движение.xlsx");
    }

    private async Task<StockBalancesViewModel> BuildStockBalancesAsync()
    {
        var rows = await _db.StockMovements
            .AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.Item)
            .GroupBy(x => new { Warehouse = x.Warehouse!.Name, Item = x.Item!.Name, Unit = x.Item!.Unit })
            .Select(g => new StockBalanceRowViewModel
            {
                Warehouse = g.Key.Warehouse,
                Item = g.Key.Item,
                Unit = g.Key.Unit,
                Balance = g.Sum(x => x.Type == StockMovementType.Receipt ? x.Quantity : -x.Quantity)
            })
            .Where(x => x.Balance != 0)
            .OrderBy(x => x.Warehouse)
            .ThenBy(x => x.Item)
            .ToListAsync();

        return new StockBalancesViewModel { Rows = rows.ToArray() };
    }

    private async Task<MovementsViewModel> BuildMovementsAsync(DateTime? from, DateTime? to)
    {
        var query = _db.StockMovements
            .AsNoTracking()
            .Include(x => x.Warehouse)
            .Include(x => x.Item)
            .AsQueryable();

        if (from.HasValue)
        {
            var utcFrom = DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc);
            query = query.Where(x => x.OccurredAt >= utcFrom);
        }

        if (to.HasValue)
        {
            var utcToExclusive = DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Utc);
            query = query.Where(x => x.OccurredAt < utcToExclusive);
        }

        var rows = await query
            .OrderByDescending(x => x.OccurredAt)
            .Take(500)
            .Select(x => new MovementRowViewModel
            {
                OccurredAtLocal = x.OccurredAt.ToLocalTime(),
                Type = x.Type == StockMovementType.Receipt ? "Приход" : "Расход",
                Warehouse = x.Warehouse!.Name,
                Item = x.Item!.Name,
                Unit = x.Item!.Unit,
                Quantity = x.Quantity,
                Comment = x.Comment
            })
            .ToListAsync();

        return new MovementsViewModel
        {
            Filter = new MovementsFilterViewModel { From = from, To = to },
            Rows = rows.ToArray()
        };
    }
}
