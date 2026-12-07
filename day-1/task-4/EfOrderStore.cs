using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Generic;
using System.Linq;

namespace LegacyShop
{
    public class EfOrderStore : IOrderStore
    {
        private readonly ShopDbContext db;

        public EfOrderStore(ShopDbContext db)
        {
            this.db = db;
        }

        private class EfTransaction : IOrderTransaction
        {
            private readonly IDbContextTransaction tx;
            public EfTransaction(IDbContextTransaction tx) { this.tx = tx; }
            public void Commit() { tx.Commit(); }
        }

        public Customer FindCustomer(int id) => db.Customers.FirstOrDefault(c => c.Id == id);

        public int CountCustomers(int id) => db.Customers.Count(c => c.Id == id);

        public Product FindProduct(int id) => db.Products.FirstOrDefault(p => p.Id == id);

        public bool ProductExists(int id) => db.Products.Any(p => p.Id == id);

        public int GetStock(int productId) => db.Products.Where(p => p.Id == productId).Select(p => p.Stock).First();

        public List<AuditLog> FindAuditLogs(string message) => db.AuditLogs.Where(a => a.Message == message).ToList();

        public List<Order> GetActiveOrders(int customerId) =>
            db.Orders.Where(o => o.CustomerId == customerId && o.Status != "CANCELLED").ToList();

        public List<Order> GetNewOrders(int customerId) =>
            db.Orders.Where(o => o.CustomerId == customerId && o.Status == "NEW").ToList();

        public IOrderTransaction BeginTransaction() => new EfTransaction(db.Database.BeginTransaction());

        public void AddOrder(Order order) => db.Orders.Add(order);

        public void AddAuditLog(AuditLog log) => db.AuditLogs.Add(log);

        public void SaveChanges() => db.SaveChanges();
    }
}
