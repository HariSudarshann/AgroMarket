using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using AgroMarketApp.Tests.Helpers;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Exceptions
{
    [TestFixture]
    [Category("Unit")]
    public class CustomExceptionTests
    {
        private static OrderService CreateOrderService(bool routeExists, Action<Mock<IProduceService>> setupProduce = null)
        {
            var produce = new Mock<IProduceService>();
            setupProduce?.Invoke(produce);

            var routes = new Mock<IDeliveryRouteService>();
            routes.Setup(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>())).Returns(routeExists);

            return new OrderService(produce.Object, routes.Object, 3, TimeSpan.Zero);
        }

        // ---------- InsufficientProduceException ----------

        [Test]
        public void InsufficientProduceException_RaisedWhenRequestExceedsStock()
        {
            var rice = TestData.MakeRice(qty: 10m);

            Assert.That(() => rice.ReduceStock(11m), Throws.TypeOf<InsufficientProduceException>());
        }

        [Test]
        public void InsufficientProduceException_NotRaisedWhenRequestWithinStock()
        {
            var rice = TestData.MakeRice(qty: 10m);

            Assert.That(() => rice.ReduceStock(10m), Throws.Nothing);
        }

        // ---------- ProduceExpiredException ----------

        [Test]
        public void ProduceExpiredException_RaisedWhenExpiredProductIsAdded()
        {
            var expired = new NonPerishable(1, 1, "Spinach", 10m, 20m,
                                            DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => order.AddItem(TestData.MakeItem(expired, 1m)),
                        Throws.TypeOf<ProduceExpiredException>());
        }

        [Test]
        public void ProduceExpiredException_NotRaisedForFreshProduce()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => order.AddItem(TestData.MakeItem(TestData.MakeRice(), 1m)), Throws.Nothing);
        }

        // ---------- InvalidListingException ----------

        [Test]
        public void InvalidListingException_RaisedWhenPriceIsNegative()
        {
            Assert.That(() => {
                new NonPerishable(1, 1, "Rice", 10m, -1m,
                                                  DateTime.Today, DateTime.Today.AddDays(10));
            },
                        Throws.TypeOf<InvalidListingException>());
        }

        [Test]
        public void InvalidListingException_NotRaisedForValidListing()
        {
            Assert.That(() => {
                new NonPerishable(1, 1, "Rice", 10m, 10m,
                                                  DateTime.Today, DateTime.Today.AddDays(10));
            },
                        Throws.Nothing);
        }

        // ---------- EmptyOrderException ----------

        [Test]
        public void EmptyOrderException_RaisedWhenOrderHasNoItems()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => order.Confirm(), Throws.TypeOf<EmptyOrderException>());
        }

        [Test]
        public void EmptyOrderException_NotRaisedWhenOrderHasItems()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => order.Confirm(), Throws.Nothing);
        }

        // ---------- DeliveryRouteNotFoundException ----------

        [Test]
        public void DeliveryRouteNotFoundException_RaisedWhenNoRouteExists()
        {
            var service = CreateOrderService(routeExists: false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => service.ConfirmOrder(order), Throws.TypeOf<DeliveryRouteNotFoundException>());
        }

        [Test]
        public void DeliveryRouteNotFoundException_NotRaisedWhenRouteExists()
        {
            var service = CreateOrderService(routeExists: true);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => service.ConfirmOrder(order), Throws.Nothing);
        }

        // ---------- StockReservationConflictException ----------

        [Test]
        public void StockReservationConflictException_RaisedWhenEveryAttemptConflicts()
        {
            var service = CreateOrderService(routeExists: true, setupProduce: p =>
                p.Setup(x => x.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()))
                 .Throws(new StockReservationConflictException("busy")));
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => service.ConfirmOrder(order), Throws.TypeOf<StockReservationConflictException>());
        }

        [Test]
        public void StockReservationConflictException_NotRaisedWhenStockIsAvailable()
        {
            var service = CreateOrderService(routeExists: true);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => service.ConfirmOrder(order), Throws.Nothing);
        }
    }
}
