using AgroMarketApp.Dao;
using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemDao _orderItemDao;
        private readonly IProduceService _produceService;

        public OrderItemService() : this(new OrderItemDao(), new ProduceService()) { }

        public OrderItemService(IOrderItemDao orderItemDao, IProduceService produceService)
        {
            this._orderItemDao = orderItemDao ?? throw new ArgumentNullException(nameof(orderItemDao));
            this._produceService = produceService ?? throw new ArgumentNullException(nameof(produceService));
        }

        public OrderItem GetOrderItemById(int orderItemId) => _orderItemDao.GetOrderItemById(orderItemId);

        public List<OrderItem> GetAllOrderItems() => _orderItemDao.GetAllOrderItems();

        // Loads the current produce, applies the expiry and stock rules, then saves.
        public int AddOrderItem(OrderItem orderItemData)
        {
            if (orderItemData == null) throw new ArgumentNullException(nameof(orderItemData));

            orderItemData.Produce = _produceService.GetProduceById(orderItemData.Produce?.ProduceID ?? 0)
                ?? throw new ArgumentException("Produce listing not found.");
            orderItemData.ValidateForOrder();

            return _orderItemDao.AddOrderItem(orderItemData);
        }

        public bool UpdateOrderItem(OrderItem orderItemData)
        {
            if (orderItemData == null) throw new ArgumentNullException(nameof(orderItemData));
            if (orderItemData.Produce == null) throw new ArgumentException("An order item needs a produce listing.");
            return _orderItemDao.UpdateOrderItem(orderItemData);
        }

        public bool DeleteOrderItem(int orderItemId) => _orderItemDao.DeleteOrderItem(orderItemId);

        public Money GetSubtotal(int orderItemId)
        {
            OrderItem item = _orderItemDao.GetOrderItemById(orderItemId)
                ?? throw new InvalidOperationException($"Order item {orderItemId} was not found.");
            return item.Subtotal();
        }
    }
}