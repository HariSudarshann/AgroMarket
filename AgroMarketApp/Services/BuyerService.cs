using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;

namespace AgroMarketApp.Services
{
    public class BuyerService : IBuyerService
    {
        private readonly IBuyerDao _buyerDao;
        private readonly IOrderService _orderService;

        public BuyerService() : this(new BuyerDao(), new OrderService()) { }

        public BuyerService(IBuyerDao buyerDao, IOrderService orderService)
        {
            this._buyerDao = buyerDao ?? throw new ArgumentNullException(nameof(buyerDao));
            this._orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        }

        // Business rule: a missing buyer is a domain error, not a null result.
        public Buyer GetBuyerById(int buyerId) =>
            _buyerDao.GetBuyerById(buyerId)
            ?? throw new BuyerNotFoundException($"Buyer with ID {buyerId} was not found.");

        public List<Buyer> GetAllBuyers() => _buyerDao.GetAllBuyers();

        public int AddBuyer(Buyer buyerData)
        {
            ValidateBuyer(buyerData);
            return _buyerDao.AddBuyer(buyerData);
        }

        public bool UpdateBuyer(Buyer buyerData)
        {
            ValidateBuyer(buyerData);
            return _buyerDao.UpdateBuyer(buyerData);
        }

        public bool DeleteBuyer(int buyerId) => _buyerDao.DeleteBuyer(buyerId);

        // The buyer must exist, then the order is checked and saved through the order service.
        public int PlaceOrder(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Buyer == null) throw new ArgumentException("Order must reference a buyer.");

            Buyer buyer = GetBuyerById(order.Buyer.BuyerID);
            buyer.PlaceOrder(order);                 // entity rule: at least one item
            return _orderService.AddOrder(order);
        }

        private static void ValidateBuyer(Buyer buyerData)
        {
            if (buyerData == null) throw new ArgumentNullException(nameof(buyerData));
            if (string.IsNullOrWhiteSpace(buyerData.ContactEmail) ||
                buyerData.ContactEmail.Count(c => c == '@') != 1)
                throw new ArgumentException("ContactEmail must contain a single '@'.");
        }
    }
}