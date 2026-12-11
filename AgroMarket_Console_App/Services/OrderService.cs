using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Exceptions;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;
using System.Threading;

namespace AgroMarket_Console_App.Services
{
    public class OrderService : IOrderService
    {
        private const int MaxConfirmAttempts = 3;

        private const string OrderSelect =
            "SELECT o.OrderID, o.OrderDate, o.Status, o.TotalAmount, " +
            "b.BuyerID, b.BusinessName, b.ContactEmail, b.City " +
            "FROM [Order] o JOIN Buyer b ON b.BuyerID = o.BuyerID";

        private const string ItemSelect =
            "SELECT oi.OrderItemID, oi.OrderID, oi.QuantityKg, " +
            $"p.ProduceID, p.FarmID, p.CropName, p.QuantityKg, p.PricePerKg, p.HarvestDate, p.BestBeforeDate " +
            "FROM OrderItem oi JOIN Produce p ON p.ProduceID = oi.ProduceID";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public OrderService()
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

        // Creates the order and all its items in one transaction (all succeed or all roll back).
        public int AddOrder(Order orderData)
        {
            if (orderData == null) throw new ArgumentNullException(nameof(orderData));
            if (orderData.Buyer == null) throw new ArgumentException("Order must have a buyer.");
            if (orderData.Items.Count == 0)
                throw new EmptyOrderException("An order must contain at least one item.");

            // Business validation BEFORE any write: reload each produce and apply the item rules.
            foreach (var item in orderData.Items)
            {
                if (item.Produce == null) throw new ArgumentException("Every order item needs a produce listing.");
                item.Produce = LoadProduce(item.Produce.ProduceID)
                    ?? throw new ArgumentException($"Produce {item.Produce.ProduceID} was not found.");
                item.ValidateForOrder();
            }
            orderData.CalculateTotal();

            db.BeginTransaction();
            try
            {
                int orderId = Convert.ToInt32(db.ExecuteScalar(
                    "INSERT INTO [Order] (BuyerID, OrderDate, Status, TotalAmount) " +
                    "VALUES (@BuyerID, @OrderDate, @Status, @TotalAmount); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    new SqlParameter("@BuyerID", orderData.Buyer.BuyerID),
                    new SqlParameter("@OrderDate", orderData.OrderDate),
                    new SqlParameter("@Status", orderData.Status),
                    new SqlParameter("@TotalAmount", orderData.TotalAmount)));

                foreach (var item in orderData.Items)
                {
                    int itemId = Convert.ToInt32(db.ExecuteScalar(
                        "INSERT INTO OrderItem (OrderID, ProduceID, QuantityKg) " +
                        "VALUES (@OrderID, @ProduceID, @QuantityKg); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                        new SqlParameter("@OrderID", orderId),
                        new SqlParameter("@ProduceID", item.Produce.ProduceID),
                        new SqlParameter("@QuantityKg", item.QuantityKg)));
                    item.OrderItemID = itemId;
                    item.OrderID = orderId;
                }

                db.Commit();
                orderData.OrderID = orderId;
                return orderId;
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        public bool UpdateOrder(Order orderData)
        {
            if (orderData == null) throw new ArgumentNullException(nameof(orderData));
            if (orderData.Buyer == null) throw new ArgumentException("Order must have a buyer.");

            return db.Execute(
                "UPDATE [Order] SET BuyerID = @BuyerID, OrderDate = @OrderDate, Status = @Status, " +
                "TotalAmount = @TotalAmount WHERE OrderID = @OrderID",
                new SqlParameter("@BuyerID", orderData.Buyer.BuyerID),
                new SqlParameter("@OrderDate", orderData.OrderDate),
                new SqlParameter("@Status", orderData.Status),
                new SqlParameter("@TotalAmount", orderData.TotalAmount),
                new SqlParameter("@OrderID", orderData.OrderID)) > 0;
        }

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

        // Confirms an order and reserves stock for every item in one transaction.
        // If another order changes the stock at the same moment, this order is retried.
        public void ConfirmOrder(int orderId)
        {
            for (int attempt = 1; ; attempt++)
            {
                try
                {
                    ConfirmOnce(orderId);
                    return;
                }
                catch (StockReservationConflictException) when (attempt < MaxConfirmAttempts)
                {
                    Thread.Sleep(100 * attempt);   // give the other order time to finish
                }
            }
        }

        // Domain operation: recalculates the total from the items and saves it.
        public Money CalculateTotal(int orderId)
        {
            Order order = GetOrderById(orderId)
                ?? throw new InvalidOperationException($"Order {orderId} was not found.");

            Money total = order.CalculateTotal();
            db.Execute("UPDATE [Order] SET TotalAmount = @Total WHERE OrderID = @OrderID",
                       new SqlParameter("@Total", total.Amount),
                       new SqlParameter("@OrderID", orderId));
            return total;
        }

        private void ConfirmOnce(int orderId)
        {
            var items = db.Query("SELECT ProduceID, QuantityKg FROM OrderItem WHERE OrderID = @OrderID",
                                 r => (ProduceId: r.GetInt32(0), Kg: r.GetDecimal(1)),
                                 new SqlParameter("@OrderID", orderId));

            if (items.Count == 0)
                throw new EmptyOrderException($"Order {orderId} has no items and cannot be confirmed.");

            // Business validation before reserving stock: every farm in the order needs a route to the buyer.
            int buyerId = db.Query("SELECT BuyerID FROM [Order] WHERE OrderID = @OrderID",
                                   r => r.GetInt32(0), new SqlParameter("@OrderID", orderId)).First();

            var farmIds = db.Query(
                "SELECT DISTINCT p.FarmID FROM OrderItem oi JOIN Produce p ON p.ProduceID = oi.ProduceID " +
                "WHERE oi.OrderID = @OrderID",
                r => r.GetInt32(0), new SqlParameter("@OrderID", orderId));

            foreach (int farmId in farmIds)
            {
                int routes = Convert.ToInt32(db.ExecuteScalar(
                    "SELECT COUNT(*) FROM DeliveryRoute WHERE FarmID = @FarmID AND BuyerID = @BuyerID",
                    new SqlParameter("@FarmID", farmId),
                    new SqlParameter("@BuyerID", buyerId)));

                if (routes == 0)
                    throw new DeliveryRouteNotFoundException(
                        $"No delivery route from farm {farmId} to buyer {buyerId}. Order {orderId} is held pending logistics setup.");
            }

            db.BeginTransaction();
            try
            {
                foreach (var item in items)
                {
                    decimal current = Convert.ToDecimal(db.ExecuteScalar(
                        "SELECT QuantityKg FROM Produce WHERE ProduceID = @ProduceID",
                        new SqlParameter("@ProduceID", item.ProduceId)));

                    if (current < item.Kg)
                        throw new InsufficientProduceException(
                            $"Produce {item.ProduceId}: {item.Kg} kg requested but only {current} kg is listed.");

                    // Optimistic check: update only if the quantity is still what we just read.
                    int rows = db.Execute(
                        "UPDATE Produce SET QuantityKg = QuantityKg - @Kg WHERE ProduceID = @ProduceID AND QuantityKg = @Expected",
                        new SqlParameter("@Kg", item.Kg),
                        new SqlParameter("@ProduceID", item.ProduceId),
                        new SqlParameter("@Expected", current));

                    if (rows == 0)
                        throw new StockReservationConflictException(
                            $"Produce {item.ProduceId} was changed by another order.");
                }

                db.Execute("UPDATE [Order] SET Status = 'Confirmed' WHERE OrderID = @OrderID",
                           new SqlParameter("@OrderID", orderId));
                db.Commit();
            }
            catch
            {
                db.Rollback();
                throw;
            }
        }

        private void LoadItems(Order order)
        {
            var items = db.Query(ItemSelect + " WHERE oi.OrderID = @OrderID",
                                 MapOrderItem, new SqlParameter("@OrderID", order.OrderID));
            foreach (var item in items) order.AttachItem(item);
        }

        private Produce LoadProduce(int produceId) =>
            db.Query($"SELECT {ProduceFactory.Columns} FROM Produce WHERE ProduceID = @ProduceID",
                     r => ProduceFactory.FromReader(r),
                     new SqlParameter("@ProduceID", produceId)).FirstOrDefault();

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
            new OrderItem(r.GetInt32(0), r.GetInt32(1), ProduceFactory.FromReader(r, 3), r.GetDecimal(2));
    }
}