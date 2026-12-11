using AgroMarket_Console_App.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Dao
{
    public interface IOrderItemService
    {
        OrderItem GetOrderItemById(int orderItemId);
        List<OrderItem> GetAllOrderItems();
        int AddOrderItem(OrderItem orderItemData);
        bool UpdateOrderItem(OrderItem orderItemData);
        bool DeleteOrderItem(int orderItemId);

        // Domain operation from the OrderItem class table
        Money GetSubtotal(int orderItemId);
    }
}
