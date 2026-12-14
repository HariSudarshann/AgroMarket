using AgroMarketApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Dao
{
    public interface IOrderItemDao
    {
        OrderItem GetOrderItemById(int orderItemId);
        List<OrderItem> GetAllOrderItems();
        int AddOrderItem(OrderItem orderItemData);
        bool UpdateOrderItem(OrderItem orderItemData);
        bool DeleteOrderItem(int orderItemId);
    }
}
