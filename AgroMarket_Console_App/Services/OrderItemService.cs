using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Exceptions;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarket_Console_App.Services
{
    public class OrderItemService : IOrderItemService
    {
        private const string ItemSelect =
            "SELECT oi.OrderItemID, oi.OrderID, oi.QuantityKg, " +
            "p.ProduceID, p.FarmID, p.CropName, p.QuantityKg, p.PricePerKg, p.HarvestDate, p.BestBeforeDate " +
            "FROM OrderItem oi JOIN Produce p ON p.ProduceID = oi.ProduceID";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public OrderItemService()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public OrderItem GetOrderItemById(int orderItemId) =>
            db.Query(ItemSelect + " WHERE oi.OrderItemID = @OrderItemID", MapOrderItem,
                     new SqlParameter("@OrderItemID", orderItemId)).FirstOrDefault();

        public List<OrderItem> GetAllOrderItems() =>
            db.Query(ItemSelect + " ORDER BY oi.OrderItemID", MapOrderItem);

        public int AddOrderItem(OrderItem orderItemData)
        {
            if (orderItemData == null) throw new ArgumentNullException(nameof(orderItemData));

            Produce current = LoadProduce(orderItemData.Produce?.ProduceID ?? 0)
                ?? throw new ArgumentException("Produce listing not found.");
            orderItemData.Produce = current;
            orderItemData.ValidateForOrder();   // expiry and available-stock rules

            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO OrderItem (OrderID, ProduceID, QuantityKg) VALUES (@OrderID, @ProduceID, @QuantityKg); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@OrderID", orderItemData.OrderID),
                new SqlParameter("@ProduceID", current.ProduceID),
                new SqlParameter("@QuantityKg", orderItemData.QuantityKg)));
            orderItemData.OrderItemID = newId;
            return newId;
        }

        public bool UpdateOrderItem(OrderItem orderItemData)
        {
            if (orderItemData == null) throw new ArgumentNullException(nameof(orderItemData));
            if (orderItemData.Produce == null) throw new ArgumentException("An order item needs a produce listing.");

            return db.Execute(
                "UPDATE OrderItem SET OrderID = @OrderID, ProduceID = @ProduceID, QuantityKg = @QuantityKg " +
                "WHERE OrderItemID = @OrderItemID",
                new SqlParameter("@OrderID", orderItemData.OrderID),
                new SqlParameter("@ProduceID", orderItemData.Produce.ProduceID),
                new SqlParameter("@QuantityKg", orderItemData.QuantityKg),
                new SqlParameter("@OrderItemID", orderItemData.OrderItemID)) > 0;
        }

        public bool DeleteOrderItem(int orderItemId) =>
            db.Execute("DELETE FROM OrderItem WHERE OrderItemID = @OrderItemID",
                       new SqlParameter("@OrderItemID", orderItemId)) > 0;

        public Money GetSubtotal(int orderItemId)
        {
            OrderItem item = GetOrderItemById(orderItemId)
                ?? throw new InvalidOperationException($"Order item {orderItemId} was not found.");
            return item.Subtotal();
        }

        private Produce LoadProduce(int produceId) =>
            db.Query($"SELECT {ProduceFactory.Columns} FROM Produce WHERE ProduceID = @ProduceID",
                     r => ProduceFactory.FromReader(r),
                     new SqlParameter("@ProduceID", produceId)).FirstOrDefault();

        private static OrderItem MapOrderItem(SqlDataReader r) =>
            new OrderItem(r.GetInt32(0), r.GetInt32(1), ProduceFactory.FromReader(r, 3), r.GetDecimal(2));
    }
}
