using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public interface IOrderService
    {
        Order GetOrderById(int orderId);
        List<Order> GetAllOrders();
        int AddOrder(Order orderData);
        bool UpdateOrder(Order orderData);
        bool DeleteOrder(int orderId);

        // Domain operations from the Order class table
        void ConfirmOrder(Order order);
        Money CalculateTotal(int orderId);
    }
}