using AgroMarketApp.Entity;


namespace AgroMarketApp.Dao
{
    public interface IOrderDao
    {
        Order GetOrderById(int orderId);        // includes the items; null when not found
        List<Order> GetAllOrders();
        int InsertOrder(Order order);           // header and items in one transaction
        bool UpdateOrder(Order order);
        bool DeleteOrder(int orderId);          // items and header in one transaction
        void UpdateTotal(int orderId, decimal total);
    }
}
