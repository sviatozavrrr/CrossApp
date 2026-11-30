namespace Core.Events;

public enum CatalogChangeKind // перелічуваний тип даних, що описує тип події
{
    Added,
    Received,
    Issued,
    Removed
}