using AgroMarket_Console_App.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Dao
{
    public interface IOrderService
    {
        Order GetOrderById(int orderId);
        List<Order> GetAllOrders();
        int AddOrder(Order orderData);
        bool UpdateOrder(Order orderData);
        bool DeleteOrder(int orderId);

        // Domain operations from the Order class table
        void ConfirmOrder(int orderId);
        Money CalculateTotal(int orderId);
    }
}
