using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class OrderDao : IOrderDao
    {
        private const string OrderSelect =
            "SELECT o.OrderID, o.OrderDate, o.Status, o.TotalAmount, " +
            "b.BuyerID, b.BusinessName, b.ContactEmail, b.City " +
            "FROM [Order] o JOIN Buyer b ON b.BuyerID = o.BuyerID";

        private const string ItemSelect =
            "SELECT oi.OrderItemID, oi.OrderID, oi.QuantityKg, " +
            "p.ProduceID, p.FarmID, p.CropName, p.QuantityKg, p.PricePerKg, p.HarvestDate, p.BestBeforeDate " +
            "FROM OrderItem oi JOIN Produce p ON p.ProduceID = oi.ProduceID";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public OrderDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Order GetOrderById(int orderId)
        {
            Order order = db.Query(OrderSelect + " WHERE o.OrderID = @OrderID",
                                   MapOrderHeader, new SqlParameter("@OrderID", orderId)).FirstOrDefault();
            if (order != null) LoadItems(order);
            return order;
        }

        public List<Order> GetAllOrders()
        {
            var orders = db.Query(OrderSelect + " ORDER BY o.OrderID", MapOrderHeader);
            foreach (var order in orders) LoadItems(order);
            return orders;
        }

        // Saves the order and every item. If any insert fails, everything is rolled back.
        public int InsertOrder(Order order)
        {
            db.BeginTransaction();
            try
            {
                int orderId = Convert.ToInt32(db.ExecuteScalar(
                    "INSERT INTO [Order] (BuyerID, OrderDate, Status, TotalAmount) " +
                    "VALUES (@BuyerID, @OrderDate, @Status, @TotalAmount); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter("@BuyerID", order.Buyer.BuyerID),
                    new SqlParameter("@OrderDate", order.OrderDate),
                    new SqlParameter("@Status", order.Status),
                    new SqlParameter("@TotalAmount", order.TotalAmount)));

                foreach (var item in order.Items)
                {
                    item.OrderItemID = Convert.ToInt32(db.ExecuteScalar(
                        "INSERT INTO OrderItem (OrderID, ProduceID, QuantityKg) " +
                        "VALUES (@OrderID, @ProduceID, @QuantityKg); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        new SqlParameter("@OrderID", orderId),
                        new SqlParameter("@ProduceID", item.Produce.ProduceID),
                        new SqlParameter("@QuantityKg", item.QuantityKg)));
                    item.OrderID = orderId;
                }

                db.Commit();
                order.OrderID = orderId;
                return orderId;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public bool UpdateOrder(Order order) =>
            db.Execute("UPDATE [Order] SET BuyerID = @BuyerID, OrderDate = @OrderDate, Status = @Status, " +
                       "TotalAmount = @TotalAmount WHERE OrderID = @OrderID",
                       new SqlParameter("@BuyerID", order.Buyer.BuyerID),
                       new SqlParameter("@OrderDate", order.OrderDate),
                       new SqlParameter("@Status", order.Status),
                       new SqlParameter("@TotalAmount", order.TotalAmount),
                       new SqlParameter("@OrderID", order.OrderID)) > 0;

        public bool DeleteOrder(int orderId)
        {
            db.BeginTransaction();
            try
            {
                db.Execute("DELETE FROM OrderItem WHERE OrderID = @OrderID", new SqlParameter("@OrderID", orderId));
                int rows = db.Execute("DELETE FROM [Order] WHERE OrderID = @OrderID", new SqlParameter("@OrderID", orderId));
                db.Commit();
                return rows > 0;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public void UpdateTotal(int orderId, decimal total) =>
            db.Execute("UPDATE [Order] SET TotalAmount = @Total WHERE OrderID = @OrderID",
                       new SqlParameter("@Total", total),
                       new SqlParameter("@OrderID", orderId));

        private void LoadItems(Order order)
        {
            var items = db.Query(ItemSelect + " WHERE oi.OrderID = @OrderID",
                                 MapOrderItem, new SqlParameter("@OrderID", order.OrderID));
            foreach (var item in items) order.AttachItem(item);
        }

        private static Order MapOrderHeader(SqlDataReader r) => new Order
        {
            OrderID = r.GetInt32(0),
            OrderDate = r.GetDateTime(1),
            Status = r.GetString(2),
            TotalAmount = r.GetDecimal(3),
            Buyer = new Buyer(r.GetInt32(4), r.GetString(5), r.GetString(6), r.GetString(7))
        };

        // Produce columns start at position 3 in ItemSelect.
        private static OrderItem MapOrderItem(SqlDataReader r) =>
            new OrderItem(r.GetInt32(0), r.GetInt32(1), ProduceDao.MapProduce(r, 3), r.GetDecimal(2));
    }
}