using LegacyShop;
using Microsoft.AspNetCore.Http;

namespace OrdersApi.Tests;

public class CreateOrderUnitTests
{
    private static FakeOrderStore StoreWithCustomerAndProducts()
    {
        var store = new FakeOrderStore();
        store.Customers[1] = new Customer { Id = 1, Name = "Test Customer", Email = "t@example.com", Tier = "GOLD", CreditLimit = 10000m };
        store.Products[1] = new Product { Id = 1, Name = "Product One", Price = 10m, Stock = 50 };
        store.Products[2] = new Product { Id = 2, Name = "Product Two", Price = 20m, Stock = 50 };
        return store;
    }

    private static CreateOrderRequest RequestFor(int customerId, int firstProductId, int secondProductId) => new()
    {
        CustomerId = customerId,
        Items = new List<CreateOrderItemRequest>
        {
            new() { ProductId = firstProductId, Quantity = 1 },
            new() { ProductId = secondProductId, Quantity = 1 }
        }
    };

    [Fact]
    public async Task CreateOrder_ProcessesEveryRequestedItem()
    {
        var store = StoreWithCustomerAndProducts();

        await OrderController.CreateOrder(RequestFor(1, 1, 2), store);

        var order = Assert.Single(store.SavedOrders);
        Assert.Equal(2, order.Items.Count);
        Assert.Contains(order.Items, i => i.ProductId == 1);
    }

    [Fact]
    public async Task CreateOrder_WithUnknownCustomer_ReturnsControlled404()
    {
        var store = StoreWithCustomerAndProducts();

        var result = await OrderController.CreateOrder(RequestFor(999, 1, 2), store);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(404, status.StatusCode);
    }

    [Fact]
    public async Task CreateOrder_WithUnknownSecondProduct_ReturnsControlled404()
    {
        var store = StoreWithCustomerAndProducts();

        var result = await OrderController.CreateOrder(RequestFor(1, 1, 999), store);

        var status = Assert.IsAssignableFrom<IStatusCodeHttpResult>(result);
        Assert.Equal(404, status.StatusCode);
    }
}
