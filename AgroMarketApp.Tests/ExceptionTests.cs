using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class ExceptionTests
    {
        // Builds an OrderService whose route check returns the given value.
        private static OrderService CreateOrderService(bool routeExists, Mock<IProduceService> produce = null)
        {
            produce ??= new Mock<IProduceService>();
            var routes = new Mock<IDeliveryRouteService>();
            routes.Setup(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>())).Returns(routeExists);

            return new OrderService(new Mock<IOrderDao>().Object, produce.Object, routes.Object, 3, TimeSpan.Zero);
        }

        // ---------- InvalidListingException ----------

        [Test]
        public void InvalidListingException_RaisedForNegativePrice()
        {
            Assert.That(() => { new NonPerishable(1, 1, "Rice", 10m, -1m, DateTime.Today, DateTime.Today.AddDays(10)); },
                        Throws.TypeOf<InvalidListingException>());
        }

        [Test]
        public void InvalidListingException_NotRaisedForValidListing()
        {
            Assert.That(() => { new NonPerishable(1, 1, "Rice", 10m, 10m, DateTime.Today, DateTime.Today.AddDays(10)); },
                        Throws.Nothing);
        }

        // ---------- InsufficientProduceException ----------

        [Test]
        public void InsufficientProduceException_RaisedWhenRequestIsMoreThanStock()
        {
            var rice = TestData.MakeRice(qty: 10m);

            Assert.That(() => { rice.ReduceStock(11m); }, Throws.TypeOf<InsufficientProduceException>());
        }

        [Test]
        public void InsufficientProduceException_NotRaisedWhenRequestIsWithinStock()
        {
            var rice = TestData.MakeRice(qty: 10m);

            Assert.That(() => { rice.ReduceStock(10m); }, Throws.Nothing);
        }

        // ---------- ProduceExpiredException ----------

        [Test]
        public void ProduceExpiredException_RaisedWhenExpiredProduceIsAdded()
        {
            var expired = new NonPerishable(1, 1, "Spinach", 10m, 20m,
                                            DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { order.AddItem(TestData.MakeItem(expired, 1m)); }, Throws.TypeOf<ProduceExpiredException>());
        }

        [Test]
        public void ProduceExpiredException_NotRaisedForFreshProduce()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { order.AddItem(TestData.MakeItem(TestData.MakeRice(), 1m)); }, Throws.Nothing);
        }

        // ---------- EmptyOrderException ----------

        [Test]
        public void EmptyOrderException_RaisedWhenOrderHasNoItems()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { order.Confirm(); }, Throws.TypeOf<EmptyOrderException>());
        }

        [Test]
        public void EmptyOrderException_NotRaisedWhenOrderHasItems()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => { order.Confirm(); }, Throws.Nothing);
        }

        // ---------- DeliveryRouteNotFoundException ----------

        [Test]
        public void DeliveryRouteNotFoundException_RaisedWhenNoRouteExists()
        {
            var service = CreateOrderService(routeExists: false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => { service.ConfirmOrder(order); }, Throws.TypeOf<DeliveryRouteNotFoundException>());
        }

        [Test]
        public void DeliveryRouteNotFoundException_NotRaisedWhenRouteExists()
        {
            var service = CreateOrderService(routeExists: true);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => { service.ConfirmOrder(order); }, Throws.Nothing);
        }

        // ---------- StockReservationConflictException ----------

        [Test]
        public void StockReservationConflictException_RaisedWhenEveryAttemptConflicts()
        {
            var produce = new Mock<IProduceService>();
            produce.Setup(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()))
                   .Throws(new StockReservationConflictException("busy"));
            var service = CreateOrderService(routeExists: true, produce: produce);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => { service.ConfirmOrder(order); }, Throws.TypeOf<StockReservationConflictException>());
        }

        [Test]
        public void StockReservationConflictException_NotRaisedWhenStockIsAvailable()
        {
            var service = CreateOrderService(routeExists: true);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => { service.ConfirmOrder(order); }, Throws.Nothing);
        }

        // ---------- BuyerNotFoundException ----------

        [Test]
        public void BuyerNotFoundException_RaisedWhenBuyerIsMissing()
        {
            var buyerDao = new Mock<IBuyerDao>();
            buyerDao.Setup(d => d.GetBuyerById(5)).Returns((Buyer)null);
            var service = new BuyerService(buyerDao.Object, new Mock<IOrderService>().Object);

            Assert.That(() => { service.GetBuyerById(5); }, Throws.TypeOf<BuyerNotFoundException>());
        }

        [Test]
        public void BuyerNotFoundException_NotRaisedWhenBuyerExists()
        {
            var buyerDao = new Mock<IBuyerDao>();
            buyerDao.Setup(d => d.GetBuyerById(5)).Returns(TestData.MakeBuyer(5));
            var service = new BuyerService(buyerDao.Object, new Mock<IOrderService>().Object);

            Assert.That(() => { service.GetBuyerById(5); }, Throws.Nothing);
        }
    }
}