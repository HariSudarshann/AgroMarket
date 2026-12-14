using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class OrderItemDao : IOrderItemDao
    {
        private const string ItemSelect =
            "SELECT oi.OrderItemID, oi.OrderID, oi.QuantityKg, " +
            "p.ProduceID, p.FarmID, p.CropName, p.QuantityKg, p.PricePerKg, p.HarvestDate, p.BestBeforeDate " +
            "FROM OrderItem oi JOIN Produce p ON p.ProduceID = oi.ProduceID";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public OrderItemDao()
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
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO OrderItem (OrderID, ProduceID, QuantityKg) " +
                "VALUES (@OrderID, @ProduceID, @QuantityKg); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@OrderID", orderItemData.OrderID),
                new SqlParameter("@ProduceID", orderItemData.Produce.ProduceID),
                new SqlParameter("@QuantityKg", orderItemData.QuantityKg)));
            orderItemData.OrderItemID = newId;
            return newId;
        }

        public bool UpdateOrderItem(OrderItem orderItemData) =>
            db.Execute("UPDATE OrderItem SET OrderID = @OrderID, ProduceID = @ProduceID, QuantityKg = @QuantityKg " +
                       "WHERE OrderItemID = @OrderItemID",
                       new SqlParameter("@OrderID", orderItemData.OrderID),
                       new SqlParameter("@ProduceID", orderItemData.Produce.ProduceID),
                       new SqlParameter("@QuantityKg", orderItemData.QuantityKg),
                       new SqlParameter("@OrderItemID", orderItemData.OrderItemID)) > 0;

        public bool DeleteOrderItem(int orderItemId) =>
            db.Execute("DELETE FROM OrderItem WHERE OrderItemID = @OrderItemID",
                       new SqlParameter("@OrderItemID", orderItemId)) > 0;

        private static OrderItem MapOrderItem(SqlDataReader r) =>
            new OrderItem(r.GetInt32(0), r.GetInt32(1), ProduceDao.MapProduce(r, 3), r.GetDecimal(2));
    }
}