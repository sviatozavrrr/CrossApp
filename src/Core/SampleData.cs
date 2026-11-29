using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Product> Products()
    {
        yield return Product.Create("P-001", "SKU-001", "Цемент М400 25кг", "шт", 120);
        yield return Product.Create("P-002", "SKU-002", "Пісок будівельний", "т", 18);
        yield return Product.Create("P-003", "SKU-003", "Цегла червона", "шт", 4200);
        yield return Product.Create("P-004", "SKU-004", "Фарба водоемульсійна", "шт", 36);
        yield return Product.Create("P-005", "SKU-005", "Шпаклівка фінішна", "кг", 250);
        yield return Product.Create("P-006", "SKU-006", "Профіль CD-60", "м", 800);
        yield return Product.Create("P-007", "SKU-007", "Саморізи 3.5x25", "уп", 140);
        yield return Product.Create("P-008", "SKU-008", "Ґрунтовка", "л", 60);
        yield return Product.Create("P-009", "SKU-009", "Плитка керамічна", "м2", 310);
        yield return Product.Create("P-010", "SKU-010", "Клей плитковий", "кг", 540);
        yield return Product.Create("P-011", "SKU-011", "Гіпсокартон", "лист", 75);
        yield return Product.Create("P-012", "SKU-012", "Стрічка армуюча", "м", 180);
        yield return Product.Create("P-013", "SKU-013", "Мінеральна вата", "уп", 95);
        yield return Product.Create("P-014", "SKU-014", "Пінопласт", "уп", 70);
        yield return Product.Create("P-015", "SKU-015", "Сітка фасадна", "рул", 45);
        yield return Product.Create("P-016", "SKU-016", "Кабель ВВГ", "м", 650);
        yield return Product.Create("P-017", "SKU-017", "Розетка подвійна", "шт", 120);
        yield return Product.Create("P-018", "SKU-018", "Вимикач", "шт", 90);
        yield return Product.Create("P-019", "SKU-019", "Труба ПВХ", "м", 210);
        yield return Product.Create("P-020", "SKU-020", "Кріплення", "уп", 160);
    }
}
