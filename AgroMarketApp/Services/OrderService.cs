
using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;

namespace AgroMarketApp.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderDao _orderDao;
        private readonly IProduceService _produceService;
        private readonly IDeliveryRouteService _routeService;
        private readonly int _maxConfirmAttempts;
        private readonly TimeSpan _retryDelay;

        public OrderService()
            : this(new OrderDao(), new ProduceService(), new DeliveryRouteService()) { }

        public OrderService(IOrderDao orderDao, IProduceService produceService, IDeliveryRouteService routeService,
                            int maxConfirmAttempts = 3, TimeSpan? retryDelay = null)
        {
            this._orderDao = orderDao ?? throw new ArgumentNullException(nameof(orderDao));
            this._produceService = produceService ?? throw new ArgumentNullException(nameof(produceService));
            this._routeService = routeService ?? throw new ArgumentNullException(nameof(routeService));
            this._maxConfirmAttempts = maxConfirmAttempts;
            this._retryDelay = retryDelay ?? TimeSpan.FromMilliseconds(100);
        }

        public Order GetOrderById(int orderId) => _orderDao.GetOrderById(orderId);

        public List<Order> GetAllOrders() => _orderDao.GetAllOrders();

        // Validates every item against current stock, then saves the order through the DAO.
        public int AddOrder(Order orderData)
        {
            ValidateOrderHasItems(orderData);

            foreach (var item in orderData.Items)
            {
                if (item.Produce == null) throw new ArgumentException("Every order item needs a produce listing.");

                item.Produce = _produceService.GetProduceById(item.Produce.ProduceID)
                    ?? throw new ArgumentException($"Produce {item.Produce.ProduceID} was not found.");
                item.ValidateForOrder();
            }

            orderData.CalculateTotal();
            return _orderDao.InsertOrder(orderData);
        }

        public bool UpdateOrder(Order orderData)
        {
            if (orderData == null) throw new ArgumentNullException(nameof(orderData));
            if (orderData.Buyer == null) throw new ArgumentException("Order must have a buyer.");
            return _orderDao.UpdateOrder(orderData);
        }

        public bool DeleteOrder(int orderId) => _orderDao.DeleteOrder(orderId);

        // Checks the rules, reserves stock, and sets the status in memory.
        // The caller saves the status afterwards with UpdateOrder.
        public void ConfirmOrder(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Buyer == null) throw new ArgumentException("Order must have a buyer.");

            if (order.Items.Count == 0)
                throw new EmptyOrderException($"Order {order.OrderID} has no items and cannot be confirmed.");

            foreach (int farmId in order.Items.Select(i => i.Produce.FarmID).Distinct())
            {
                if (!_routeService.RouteExists(farmId, order.Buyer.BuyerID))
                    throw new DeliveryRouteNotFoundException(
                        $"No delivery route from farm {farmId} to buyer {order.Buyer.BuyerID}. " +
                        "Order is held pending logistics setup.");
            }

            ReserveStock(order);
            order.Confirm();
        }

        // Calculates the total and saves it through the DAO.
        public Money CalculateTotal(int orderId)
        {
            Order order = _orderDao.GetOrderById(orderId)
                ?? throw new InvalidOperationException($"Order {orderId} was not found.");

            Money total = order.CalculateTotal();
            _orderDao.UpdateTotal(orderId, total.Amount);
            return total;
        }

        // Reserves stock for each item. A conflict retries the whole reservation.
        // Any other failure gives back what was already reserved.
        private void ReserveStock(Order order)
        {
            for (int attempt = 1; ; attempt++)
            {
                var reserved = new List<OrderItem>();
                try
                {
                    foreach (var item in order.Items)
                    {
                        _produceService.ReduceStock(item.Produce.ProduceID, item.QuantityKg);
                        reserved.Add(item);
                    }
                    return;
                }
                catch (StockReservationConflictException) when (attempt < _maxConfirmAttempts)
                {
                    ReleaseStock(reserved);
                    Thread.Sleep(_retryDelay);
                }
                catch
                {
                    ReleaseStock(reserved);
                    throw;
                }
            }
        }

        private void ReleaseStock(List<OrderItem> reserved)
        {
            foreach (var item in reserved)
            {
                _produceService.RestoreStock(item.Produce.ProduceID, item.QuantityKg);
            }
        }

        private static void ValidateOrderHasItems(Order orderData)
        {
            if (orderData == null) throw new ArgumentNullException(nameof(orderData));
            if (orderData.Buyer == null) throw new ArgumentException("Order must have a buyer.");
            if (orderData.Items.Count == 0)
                throw new EmptyOrderException("An order must contain at least one item.");
        }
    }
}