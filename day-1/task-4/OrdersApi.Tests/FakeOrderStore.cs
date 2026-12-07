using LegacyShop;

namespace OrdersApi.Tests;

public class FakeOrderStore : IOrderStore
{
    private class NoOpTransaction : IOrderTransaction
    {
        public void Commit() { }
    }

    private int _nextOrderId = 1;

    public Dictionary<int, Customer> Customers { get; } = new();
    public Dictionary<int, Product> Products { get; } = new();
    public List<Order> SavedOrders { get; } = new();
    public List<AuditLog> AuditLogs { get; } = new();

    public Customer FindCustomer(int id) => Customers.GetValueOrDefault(id);

    public int CountCustomers(int id) => Customers.ContainsKey(id) ? 1 : 0;

    public Product FindProduct(int id) => Products.GetValueOrDefault(id);

    public bool ProductExists(int id) => Products.ContainsKey(id);

    public int GetStock(int productId) => Products[productId].Stock;

    public List<AuditLog> FindAuditLogs(string message) => AuditLogs.Where(a => a.Message == message).ToList();

    public List<Order> GetActiveOrders(int customerId) =>
        SavedOrders.Where(o => o.CustomerId == customerId && o.Status != "CANCELLED").ToList();

    public List<Order> GetNewOrders(int customerId) =>
        SavedOrders.Where(o => o.CustomerId == customerId && o.Status == "NEW").ToList();

    public IOrderTransaction BeginTransaction() => new NoOpTransaction();

    public void AddOrder(Order order)
    {
        order.Id = _nextOrderId++;
        SavedOrders.Add(order);
    }

    public void AddAuditLog(AuditLog log) => AuditLogs.Add(log);

    public void SaveChanges() { }
}
