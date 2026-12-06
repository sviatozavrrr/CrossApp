# CrossApp
Наскрізний проєкт з крос-платформного програмування.

Предметна область: Склад. 
Сутності: Product (товар), StockBatch (партія), Warehouse (склад), Movement (переміщення).
Призначення: облік залишків товарів по партіях.

## Структура рішення (Solution)
```
CrossApp/
├── CrossApp.slnx
├── README.md
├── .gitignore
├── data/
│   └── sample.csv
└── src/
    ├── Core/
    │   ├── Core.csproj
    │   ├── EnvironmentInfo.cs
    │   ├── SampleData.cs
    │   ├── Abstractions/
    │   │   └── ICatalogStore.cs
    │   ├── Domain/
    │   │   └── Product.cs
    │   ├── Dto/
    │   │   ├── ProductDto.cs
    │   │   └── ImportResult.cs
    │   ├── import/
    │   │   └── ProductCsvImporter.cs
    │   ├── Events/
    │   │   ├── CatalogChangeKind.cs
    │   │   └── CatalogChangedEventArgs.cs
    │   ├── Services/
    │   │   └── CatalogService.cs
    │   ├── Storage/
    │   │   ├── InMemoryCatalogStore.cs
    │   │   └── FileCatalogStore.cs
    │   └── Reports/
    │       ├── StockLine.cs
    │       ├── GroupSummary.cs
    │       └── ReportService.cs
    └── Cli/
        ├── Cli.csproj
        └── Program.cs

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

### Лабораторна робота №6 — Доменні події

У проєкті CrossApp реалізовано механізм доменних подій для повідомлення про зміни стану складу.

Реалізовані компоненти

CatalogChangeKind — перелік типів змін: Added, Received, Issued, Removed.

CatalogChangedEventArgs — клас даних події.

CatalogService.Changed — подія, що виникає після успішної операції.

FindAll(Func<Product, bool>) — пошук товарів за умовою.

OnCatalogChanged — обробник події з виведенням у консоль та записом у файл.

### Робота з подіями

Реалізовано два підписники: перший виводить повідомлення в консоль і записує його в журнал logs/app.log, другий підраховує кількість отриманих подій за допомогою лямбда-виразу.

Після відписки першого обробника операції зі складом продовжуються, але нові повідомлення не виводяться та не записуються до журналу.

У випадку порушення інваріантів подія не виникає.

## Лабораторна робота №7 — Звіти через LINQ

### Мета

Реалізувати аналітичне опрацювання колекції товарів 
засобами LINQ to Objects: фільтрацію, сортування, 
проєкцію, групування та агрегатні операції.
Дослідити особливості відкладеного виконання LINQ-запитів.

### Реалізовані компоненти

- `StockLine` — DTO рядка звіту про товар.
- `GroupSummary` — DTO результату групування.
- `ReportService` — сервіс формування аналітичних звітів.

### Реалізовані LINQ-запити

| Метод | Призначення | Оператори LINQ |
|-------|-------------|----------------|
| LowStock | Пошук дефіцитних товарів | Where, OrderBy, ThenBy, Select |
| TopByQuantity | Топ-N товарів за залишком | OrderByDescending, ThenBy, Take, Select |
| ByUnit | Групування за одиницею вимірювання | GroupBy, Select, Count, Sum |
| Totals | Загальна статистика залишків | Count, Sum, Average, Max |
| DeferredDemo | Демонстрація відкладеного виконання | Where, Count, ToList |

### Команди запуску
Топ-5 товарів за залишком:

    dotnet run --project src/Cli -- report-top

Товари із залишком менше 10:

    dotnet run --project src/Cli -- report-low

Групування за одиницями вимірювання:

    dotnet run --project src/Cli -- report-groups

Загальна статистика:

    dotnet run --project src/Cli -- report-sum

Демонстрація відкладеного виконання:

    dotnet run --project src/Cli -- report-deferred

Використання файлового сховища:

    dotnet run --project src/Cli -- --file report-top

За відсутності аргументів виконується команда report-top.
Без прапорця --file використовується сховище в пам'яті
з 20 демонстраційними товарами.

### Відкладене виконання LINQ

Під час створення запиту за допомогою Where
фільтрація колекції ще не виконується.
Запит виконується під час виклику Count() або ToList().
Тому після додавання нового дефіцитного товару
повторний виклик Count() повертає інший результат.
Метод ToList() матеріалізує результат запиту,
завдяки чому очищення початкового списку
не змінює кількість елементів у знімку.

### Архітектурні особливості

- Усі LINQ-запити розміщені в Core.Reports.
- ReportService не залежить від конкретного сховища.
- Методи звітів приймають IEnumerable<Product>.
- Табличні звіти повертають DTO замість доменних сутностей.
- Для детермінованого сортування використовується ThenBy.
- Передбачено обробку порожніх колекцій.
- Program.cs відповідає за вибір сховища, обробку
  команд та виведення результатів.
- Використовується LINQ to Objects без PLINQ.
- Попередні доменні сутності, сховища, сервіси
  та механізм подій збережено в Core.