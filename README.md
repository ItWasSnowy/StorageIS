# StorageIS — прототип системы складского учета

## 1. Назначение проекта
StorageIS — монолитное веб‑приложение на **ASP.NET Core MVC** для ведения складского учета:
- справочники **Склады** и **Номенклатура**
- документы движения **Приход/Расход**
- отчеты **Остатки** и **Движение за период**
- экспорт отчетов в **Excel**
- регистрация/вход и разграничение прав по ролям

Все страницы и сообщения интерфейса ориентированы на русский язык.

---

## 2. Технологии
- **.NET / ASP.NET Core 8 (MVC)**
- **Entity Framework Core 8**
- **SQL Server LocalDB** (по умолчанию через connection string в `appsettings.json`)
- **ASP.NET Core Identity** (аутентификация/авторизация, роли)
- **Bootstrap 5** (верстка UI)
- **ClosedXML** (экспорт отчетов в Excel `.xlsx`)

См. зависимости в `StorageIS/StorageIS.csproj`.

---

## 3. Архитектура (высокоуровнево)
Проект построен как **монолит** с разделением по слоям/папкам:

- **Domain**
  - `Entities` — доменные сущности (Warehouse, Item, StockMovement)
  - `Enums` — перечисления (StockMovementType)
- **Infrastructure**
  - `Persistence` — `AppDbContext` (EF Core + IdentityDbContext)
  - `Identity` — `ApplicationUser`, `AppRoles`, сидинг ролей/пользователей
  - `Seed` — демо‑сидинг данных (склады/товары/движения)
- **Controllers** — MVC контроллеры (Account, Warehouses, Items, Documents, Reports, AdminUsers)
- **ViewModels** — модели представления для форм/страниц
- **Views** — Razor‑представления

### 3.1. Поток данных
- UI (Razor Views) отправляет данные в контроллеры через формы.
- Контроллеры валидируют входные данные (`ModelState`) и работают с БД через `AppDbContext`.
- Для отчетов используется чтение из `StockMovements` и агрегация (GroupBy/Sum).

---

## 4. База данных и EF Core
### 4.1. Контекст данных
`Infrastructure/Persistence/AppDbContext.cs`:
- наследуется от `IdentityDbContext<ApplicationUser>`
- содержит `DbSet`:
  - `Warehouses`
  - `Items`
  - `StockMovements`

### 4.2. Миграции
Миграции лежат в `StorageIS/Migrations`.
При старте приложения выполняется:
- `db.Database.Migrate()` — применение миграций

---

## 5. Аутентификация и роли
### 5.1. Роли
`Infrastructure/Identity/AppRoles.cs`:
- `Admin`
- `Manager`
- `Employee`

### 5.2. Правила доступа (основные)
- **Admin**
  - управление справочниками (склады/номенклатура)
  - управление ролями пользователей
  - доступ к отчетам
  - может создавать документы (приход/расход)
- **Employee**
  - создание документов (приход/расход)
- **Manager**
  - просмотр отчетов

### 5.3. Тестовые пользователи
Сидинг пользователей выполняется в `Infrastructure/Identity/IdentityDataSeeder.cs`.

- `admin@storageis.local` / `Admin123!` — роль `Admin`
- `manager@storageis.local` / `Manager123!` — роль `Manager`
- `employee@storageis.local` / `Employee123!` — роль `Employee`

---

## 6. Основные разделы и контроллеры
### 6.1. AccountController
`Controllers/AccountController.cs`
- `GET /Account/Login` — страница входа
- `POST /Account/Login` — вход
- `GET /Account/Register` — регистрация
- `POST /Account/Register` — регистрация (по умолчанию назначается роль `Employee`)
- `POST /Account/Logout` — выход
- `GET /Account/Profile` — профиль пользователя
- `GET /Account/AccessDenied` — отказ в доступе

### 6.2. Справочники
#### WarehousesController (только Admin)
`Controllers/WarehousesController.cs`
- CRUD по складам

#### ItemsController (только Admin)
`Controllers/ItemsController.cs`
- CRUD по номенклатуре

### 6.3. Документы движения
`Controllers/DocumentsController.cs` (роли: `Admin`, `Employee`)
- `GET /Documents/Receipt` — форма прихода
- `POST /Documents/Receipt` — создание движения типа `Receipt`
- `GET /Documents/Issue` — форма расхода
- `POST /Documents/Issue` — создание движения типа `Issue`

**Примечание:** остатки не вводятся вручную — они вычисляются из движений.

### 6.4. Отчеты
`Controllers/ReportsController.cs` (роли: `Admin`, `Manager`)
- `GET /Reports/Index` — список отчетов
- `GET /Reports/StockBalances` — остатки
- `GET /Reports/StockBalancesExcel` — экспорт остатков в Excel
- `GET /Reports/Movements` — движение за период (фильтр по датам)
- `GET /Reports/MovementsExcel` — экспорт движения в Excel

### 6.5. Администрирование
`Controllers/AdminUsersController.cs` (роль: `Admin`)
- `GET /AdminUsers` — список пользователей и их ролей
- `GET /AdminUsers/EditRoles/{id}` — форма назначения ролей
- `POST /AdminUsers/EditRoles` — сохранение ролей

---

## 7. Демонстрационные данные
`Infrastructure/Seed/DemoDataSeeder.cs`
- создаёт склады/товары/движения при первом запуске **если таблицы пустые**

---

## 8. Запуск проекта (кратко)
1) Восстановить зависимости:
```powershell
dotnet restore
```

2) Применить миграции:
```powershell
dotnet ef database update
```

3) Запустить:
```powershell
dotnet run
```

По умолчанию используется SQL Server LocalDB и БД `StorageIS`.

---

## 9. PlantUML диаграммы

### 9.1. ER‑диаграмма (ERD)
Ниже упрощенная ER‑диаграмма основных таблиц (Identity показан укрупненно).

```plantuml
@startuml
hide circle
skinparam linetype ortho

entity "Warehouses" as Warehouses {
  * Id : int
  --
  Name : nvarchar(200)
  Description : nvarchar(500)
  IsActive : bit
}

entity "Items" as Items {
  * Id : int
  --
  Name : nvarchar(200)
  Sku : nvarchar(50)
  Unit : nvarchar(20)
  IsActive : bit
}

entity "StockMovements" as StockMovements {
  * Id : bigint
  --
  OccurredAt : datetime2
  Type : int
  WarehouseId : int
  ItemId : int
  Quantity : decimal(18,4)
  Comment : nvarchar(500)
}

entity "AspNetUsers" as AspNetUsers {
  * Id : nvarchar(450)
  --
  Email : nvarchar(256)
  UserName : nvarchar(256)
}

entity "AspNetRoles" as AspNetRoles {
  * Id : nvarchar(450)
  --
  Name : nvarchar(256)
}

entity "AspNetUserRoles" as AspNetUserRoles {
  * UserId : nvarchar(450)
  * RoleId : nvarchar(450)
}

StockMovements }o--|| Warehouses : WarehouseId
StockMovements }o--|| Items : ItemId

AspNetUserRoles }o--|| AspNetUsers : UserId
AspNetUserRoles }o--|| AspNetRoles : RoleId

@enduml
```

### 9.2. Use Case диаграмма (на русском)

```plantuml
@startuml
left to right direction
skinparam actorStyle awesome

actor "Администратор" as Admin
actor "Менеджер" as Manager
actor "Сотрудник" as Employee

rectangle "StorageIS" {
  usecase "Вход/Выход" as UC_Login
  usecase "Просмотр профиля" as UC_Profile

  usecase "Управление складами\n(CRUD)" as UC_Warehouses
  usecase "Управление номенклатурой\n(CRUD)" as UC_Items

  usecase "Оформить приход" as UC_Receipt
  usecase "Оформить расход" as UC_Issue

  usecase "Просмотр отчета\nОстатки" as UC_Balances
  usecase "Просмотр отчета\nДвижение" as UC_Movements
  usecase "Экспорт в Excel" as UC_Excel

  usecase "Управление ролями\nпользователей" as UC_Roles
}

Admin --> UC_Login
Admin --> UC_Profile
Admin --> UC_Warehouses
Admin --> UC_Items
Admin --> UC_Receipt
Admin --> UC_Issue
Admin --> UC_Balances
Admin --> UC_Movements
Admin --> UC_Excel
Admin --> UC_Roles

Manager --> UC_Login
Manager --> UC_Profile
Manager --> UC_Balances
Manager --> UC_Movements
Manager --> UC_Excel

Employee --> UC_Login
Employee --> UC_Profile
Employee --> UC_Receipt
Employee --> UC_Issue

UC_Balances --> UC_Excel : <<include>>
UC_Movements --> UC_Excel : <<include>>

@enduml
```

---

## 10. Примечания
- Остатки — вычисляемые, формируются из `StockMovements` (Receipt = +, Issue = -).
- Для локализации ошибок ввода чисел используется переопределение сообщений model binding в `Program.cs`.
