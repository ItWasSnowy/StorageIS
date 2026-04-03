using Microsoft.EntityFrameworkCore;
using StorageIS.Domain.Entities;
using StorageIS.Domain.Enums;
using StorageIS.Infrastructure.Persistence;
using Microsoft.Data.SqlClient;

namespace StorageIS.Infrastructure.Seed;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        try
        {
            if (await db.Warehouses.AnyAsync() || await db.Items.AnyAsync() || await db.StockMovements.AnyAsync())
            {
                return;
            }
        }
        catch (SqlException)
        {
            return;
        }

        var warehouses = new[]
        {
            new Warehouse { Name = "Основной склад", Description = "Центральный склад", IsActive = true },
            new Warehouse { Name = "Склад №2", Description = "Дополнительный склад", IsActive = true }
        };

        var items = new[]
        {
            new Item { Name = "Кабель UTP 10м", Sku = "CAB-UTP-10", Unit = "шт", IsActive = true },
            new Item { Name = "Батарейки AA", Sku = "BAT-AA", Unit = "уп", IsActive = true },
            new Item { Name = "Скотч прозрачный", Sku = "TAPE-CLR", Unit = "шт", IsActive = true },
            new Item { Name = "Ручка синяя", Sku = "PEN-BLU", Unit = "шт", IsActive = true },
            new Item { Name = "Бумага A4", Sku = "PAPER-A4", Unit = "пач", IsActive = true }
        };

        db.Warehouses.AddRange(warehouses);
        db.Items.AddRange(items);
        await db.SaveChangesAsync();

        var w1 = warehouses[0];
        var w2 = warehouses[1];

        var now = DateTime.UtcNow;

        var movements = new[]
        {
            new StockMovement { OccurredAt = now.AddDays(-10), Type = StockMovementType.Receipt, WarehouseId = w1.Id, ItemId = items[0].Id, Quantity = 20, Comment = "Стартовое заполнение" },
            new StockMovement { OccurredAt = now.AddDays(-9), Type = StockMovementType.Receipt, WarehouseId = w1.Id, ItemId = items[1].Id, Quantity = 15, Comment = "Стартовое заполнение" },
            new StockMovement { OccurredAt = now.AddDays(-8), Type = StockMovementType.Receipt, WarehouseId = w1.Id, ItemId = items[4].Id, Quantity = 30, Comment = "Стартовое заполнение" },
            new StockMovement { OccurredAt = now.AddDays(-7), Type = StockMovementType.Issue, WarehouseId = w1.Id, ItemId = items[0].Id, Quantity = 3, Comment = "Выдача сотруднику" },
            new StockMovement { OccurredAt = now.AddDays(-6), Type = StockMovementType.Issue, WarehouseId = w1.Id, ItemId = items[1].Id, Quantity = 2, Comment = "Расход" },

            new StockMovement { OccurredAt = now.AddDays(-5), Type = StockMovementType.Receipt, WarehouseId = w2.Id, ItemId = items[2].Id, Quantity = 40, Comment = "Поступление" },
            new StockMovement { OccurredAt = now.AddDays(-4), Type = StockMovementType.Receipt, WarehouseId = w2.Id, ItemId = items[3].Id, Quantity = 50, Comment = "Поступление" },
            new StockMovement { OccurredAt = now.AddDays(-3), Type = StockMovementType.Issue, WarehouseId = w2.Id, ItemId = items[3].Id, Quantity = 10, Comment = "Расход" }
        };

        db.StockMovements.AddRange(movements);
        await db.SaveChangesAsync();
    }
}
