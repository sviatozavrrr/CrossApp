# CrossApp
Наскрізний проєкт з крос-платформного програмування.

Предметна область: Склад. 
Сутності: Product (товар), StockBatch (партія), Warehouse (склад), Movement (переміщення).
Призначення: облік залишків товарів по партіях.

## Структура рішення (Solution)
CrossApp/
├── CrossApp.sln
├── README.md
├── .gitignore
└── src/
    ├── Core/                 (Бібліотека класів із спільною логікою)
    │   ├── Core.csproj
    │   ├── EnvironmentInfo.cs
    │   ├── Dto/              (record-типи формату даних - тиждень 3)
    │   ├── Domain/           (сутності з поведінкою та інваріантами - тиждень 4)
    │   └── Storage/          (реалізації сховищ - тиждень 5)
    └── Cli/                  (Консольний клієнт)
        ├── Cli.csproj
        └── Program.cs

*Примітка: каталоги Dto, Domain та Storage містять файли `.gitkeep`, оскільки порожні каталоги Git не зберігає.*

## Запуск та збірка
* **Збірка:** `dotnet build`
* **Запуск (таблицею):** `dotnet run --project src/Cli`
* **Запуск у форматі JSON (додаткове завдання):** `dotnet run --project src/Cli -- --json`
* **Запуск з каталогу publish:** `.\src\Cli\bin\Release\net10.0\win-x64\publish\Cli.exe`
* **dotnet run --project src/Cli -- --import data/sample.csv** `Запуск імпорту CSV`

## Публікація та порівняння режимів
| RID | Режим | Розмір publish | Потрібен встановлений runtime |
| :--- | :--- | :--- | :--- |
| win-x64 | framework-dependent | ~0.2 МБ | так (.NET 10) |
| win-x64 | self-contained | ~76.9 МБ | ні |

*Команди для публікації:*
* `dotnet publish src/Cli -c Release -r win-x64 --self-contained false`
* `dotnet publish src/Cli -c Release -r win-x64 --self-contained true`

*Порівняння розмірів self-contained publish:*
* **win-x64**: 153 МБ
* **linux-x64**: 157 МБ

## Середовище
* .NET SDK 10.0
* Windows 11 x64

## Лабораторна робота №4 — Доменна модель

Створено доменну сутність Product у просторі імен Core.Domain.

### Основні можливості
- Створення товару через фабричний метод Create().
- Реєстрація надходження товару через RegisterArrival().
- Видача товару через Issue().
- Перетворення доменної сутності в DTO та назад.
- Перевірка інваріантів і обробка винятків.

### Інваріанти
1. Ідентифікатор товару не може бути порожнім.
2. SKU товару не може бути порожнім.
3. Назва та одиниця вимірювання обов'язкові.
4. Початковий залишок не може бути від'ємним.
5. Кількість надходження та видачі має бути більшою за нуль.
6. Не можна видати більше товару, ніж є на складі.
7. Надходження не повинно призводити до переповнення int.

## Лабораторна робота 5 — сервісний шар і два сховища

- **Домен:** склад; головна сутність `Core.Domain.Product` із захищеним залишком.
- **Інваріанти:** непорожні Id, SKU, Name та Unit; невід'ємний початковий залишок; прихід і видача лише додатні; не можна видати більше наявного залишку.
- **Контракт:** `Core.Abstractions.ICatalogStore` (`List`, `GetById`, `Add`, `Update`, `Remove`).
- **Реалізації:** `Core.Storage.InMemoryCatalogStore` (словник у пам'яті) і `Core.Storage.FileCatalogStore` (JSON на диску).
- **Сервіс:** `Core.Services.CatalogService` (додавання, прихід, видача, пошук, перелік, видалення).
- **Ручний DI:** у `src/Cli/Program.cs` обирається реалізація за прапорцем `--file`; об'єкт `ICatalogStore` передається в конструктор `CatalogService`. DI-контейнер не використовується.

### Команди (з кореня репозиторію)

```powershell
dotnet build
dotnet run --project src/Cli
dotnet run --project src/Cli -- --file
dotnet run --project src/Cli -- --file
dotnet run --project src/Cli -- --import data/sample.csv
```

Без `--file` демонстраційні 20 записів створюються заново при кожному запуску; додані дані після завершення програми зникають. З `--file` дані накопичуються після запусків і зберігаються у `src/Cli/bin/Debug/net10.0/data/catalog.json` (для Debug-запуску); шлях друкується на початку виконання. JSON містить список `ProductDto`, сутності відновлюються через `Product.FromDto` з перевіркою інваріантів. `--import` лишився для демонстрації лабораторної №3.

### Схема залежностей

`Cli → CatalogService → ICatalogStore ← InMemoryCatalogStore | FileCatalogStore`

В обох режимах виконуються ті самі сервісні операції, а дублікат ідентифікатора та пошук відсутнього товару породжують зрозумілі винятки. На тижні 11 можна буде додати реалізацію `ICatalogStore` для бази даних без зміни бізнес-логіки сервісу.
