using System;
using System.Collections.Generic;

namespace LegacyShop
{
    public interface IOrderTransaction
    {
        void Commit();
    }

    public interface IOrderStore
    {
        Customer FindCustomer(int id);
        int CountCustomers(int id);
        Product FindProduct(int id);
        bool ProductExists(int id);
        int GetStock(int productId);
        List<AuditLog> FindAuditLogs(string message);
        List<Order> GetActiveOrders(int customerId);
        List<Order> GetNewOrders(int customerId);
        IOrderTransaction BeginTransaction();
        void AddOrder(Order order);
        void AddAuditLog(AuditLog log);
        void SaveChanges();
    }
}
