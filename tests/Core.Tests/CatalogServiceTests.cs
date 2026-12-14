using Core.Domain;
using Core.Events;
using Core.Services;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public class CatalogServiceTests
{
    [Fact]
    public void Receive_WithNegativeQuantity_Throws_AndKeepsState() // тест перевіряє, що при спробі отримати товар з від'ємною кількістю, виникає виняток і стан каталогу залишається незмінним
    {
        var store = new InMemoryCatalogStore();
        var service = new CatalogService(store);

        var p = service.Add(
            "SKU-1", "Кабель", "м", 10);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => service.Receive(p.Id, -5));

        Assert.Equal(
            10, store.GetById(p.Id)!.Quantity);
    }

    [Fact]
    public void Add_RaisesChangedExactlyOnce() // тест перевіряє, що подія зміни каталогу викликається лише один раз при додаванні нового товару
    {
        var service = new CatalogService(
            new InMemoryCatalogStore());

        var events = new List<CatalogChangedEventArgs>();

        service.Changed += (_, e) => events.Add(e);

        service.Add("SKU-2", "Гвинт", "шт", 7);

        Assert.Single(events);

        Assert.Equal(
            CatalogChangeKind.Added, events[0].Kind);

        Assert.Equal(7, events[0].QuantityAfter);
    }

    [Fact]
    public void Issue_AboveStock_ThrowsDomainException() // тест перевіряє, що при спробі видати товар у кількості, що перевищує наявний залишок, виникає виняток DomainException і стан каталогу залишається незмінним
    {
        var product = Product.Create(
            "P-1", "SKU-1", "Кабель", "м", 10);

        Assert.Throws<DomainException>(
            () => product.Issue(20));

        Assert.Equal(10, product.Quantity);
    }

    [Fact]
    public void FailedOperation_DoesNotRaiseEvent() // тест перевіряє, що при невдалій операції подія не викликається
    {
        var service = new CatalogService(
            new InMemoryCatalogStore());

        var p = service.Add(
            "SKU-1", "Кабель", "м", 10);

        int events = 0;

        service.Changed += (_, _) => events++;

        Assert.Throws<DomainException>(
            () => service.Issue(p.Id, 20));

        Assert.Equal(0, events);
        Assert.Equal(10, p.Quantity);
    }
}