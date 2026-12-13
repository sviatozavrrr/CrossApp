namespace Core.Reports;

public sealed record GroupSummary( // клас, що описує підсумкову інформацію про групу товарів
    string Key,
    int Count,
    int TotalQuantity);