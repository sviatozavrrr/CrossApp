namespace Core.Reports;

public sealed record StockLine( // клас, що описує рядок звіту про залишки
    string Sku,
    string Name,
    int Quantity,
    string Unit);