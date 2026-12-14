using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests
{
    // The DAO and the other services are Moq mocks. No database is used.
    [TestFixture]
    [Category("Unit")]
    public class OrderServiceTests
    {
        private Mock<IOrderDao> orderDao;
        private Mock<IProduceService> produce;
        private Mock<IDeliveryRouteService> routes;

        [SetUp]
        public void SetUp()
        {
            orderDao = new Mock<IOrderDao>();
            produce = new Mock<IProduceService>();
            routes = new Mock<IDeliveryRouteService>();

            // Default: every farm has a route to every buyer.
            routes.Setup(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
        }

        private OrderService CreateService(int maxAttempts = 3) =>
            new OrderService(orderDao.Object, produce.Object, routes.Object, maxAttempts, TimeSpan.Zero);

        // ---------- TC03: empty order ----------

        [Test]
        [Property("TestCase", "TC03")]
        public void ConfirmOrder_EmptyOrder_RaisesEmptyOrderException_BeforeAnyOtherCall()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { CreateService().ConfirmOrder(order); }, Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("Order 1 has no items and cannot be confirmed."));

            routes.Verify(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        [Property("TestCase", "TC03")]
        public void AddOrder_EmptyOrder_RaisesEmptyOrderException_AndNothingIsInserted()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { CreateService().AddOrder(order); }, Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("An order must contain at least one item."));
            orderDao.Verify(d => d.InsertOrder(It.IsAny<Order>()), Times.Never);
        }

        // ---------- TC05: no delivery route ----------

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_NoRoute_RaisesDeliveryRouteNotFoundException_WithHoldMessage()
        {
            routes.Setup(r => r.RouteExists(1, 1)).Returns(false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(farmId: 1), 5m));

            Assert.That(() => { CreateService().ConfirmOrder(order); }, Throws.TypeOf<DeliveryRouteNotFoundException>()
                .With.Message.Contains("Order is held pending logistics setup."));
        }

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_NoRoute_LeavesOrderPlaced_AndReservesNoStock()
        {
            routes.Setup(r => r.RouteExists(1, 1)).Returns(false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(farmId: 1), 5m));

            Assert.That(() => { CreateService().ConfirmOrder(order); }, Throws.TypeOf<DeliveryRouteNotFoundException>());

            Assert.That(order.Status, Is.EqualTo("Placed"));
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        // ---------- TC04: expired produce at the service level ----------

        [Test]
        [Property("TestCase", "TC04")]
        public void AddOrder_ExpiredProduce_RaisesProduceExpiredException_AndNothingIsInserted()
        {
            var expired = new NonPerishable(9, 1, "Spinach", 10m, 20m,
                                            DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1));
            produce.Setup(p => p.GetProduceById(9)).Returns(expired);

            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };
            order.AttachItem(TestData.MakeItem(expired, 1m));   // AttachItem skips the rules, so the service must check

            Assert.That(() => { CreateService().AddOrder(order); }, Throws.TypeOf<ProduceExpiredException>());
            orderDao.Verify(d => d.InsertOrder(It.IsAny<Order>()), Times.Never);
        }

        // ---------- TC06: stock conflict and retry ----------

        // Conflict on the tomato on the first try. Rice is reserved, then undone, then reserved again on the retry.
        [Test]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_ConflictOnSecondItem_RetriesAndConfirms()
        {
            int tomatoCalls = 0;
            produce.Setup(p => p.ReduceStock(2, 3m))
                   .Callback(() =>
                   {
                       tomatoCalls++;
                       if (tomatoCalls == 1) throw new StockReservationConflictException("busy");
                   });

            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2), 3m));

            Assert.That(() => { CreateService().ConfirmOrder(order); }, Throws.Nothing);

            Assert.That(order.Status, Is.EqualTo("Confirmed"));
            produce.Verify(p => p.RestoreStock(1, 5m), Times.Once);
            produce.Verify(p => p.ReduceStock(1, 5m), Times.Exactly(2));
        }

        // Conflict on every try: the exception is raised after the last try, and each try is undone.
        [Test]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_ConflictOnEveryAttempt_RaisesConflictException_AndReleasesEachAttempt()
        {
            produce.Setup(p => p.ReduceStock(2, 3m)).Throws(new StockReservationConflictException("busy"));

            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2), 3m));

            Assert.That(() => { CreateService(maxAttempts: 3).ConfirmOrder(order); },
                        Throws.TypeOf<StockReservationConflictException>().With.Message.EqualTo("busy"));

            produce.Verify(p => p.RestoreStock(1, 5m), Times.Exactly(3));
            Assert.That(order.Status, Is.EqualTo("Placed"));
        }

        // Boundary with 3 tries: 2 conflicts still confirm, 3 conflicts do not.
        [TestCase(2, true)]
        [TestCase(3, false)]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_RetryBoundary_ConfirmsOnlyWhileAttemptsRemain(int conflictsBeforeSuccess, bool shouldConfirm)
        {
            int calls = 0;
            produce.Setup(p => p.ReduceStock(1, 5m))
                   .Callback(() =>
                   {
                       calls++;
                       if (calls <= conflictsBeforeSuccess) throw new StockReservationConflictException("busy");
                   });

            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(id: 1), 5m));
            Constraint expected = shouldConfirm
                ? Throws.Nothing
                : Throws.TypeOf<StockReservationConflictException>();

            Assert.That(() => { CreateService(maxAttempts: 3).ConfirmOrder(order); }, expected);
        }

        // ---------- TC02 inside the workflow ----------

        [Test]
        [Property("TestCase", "TC02")]
        public void ConfirmOrder_StockRunsOutOnSecondItem_RaisesInsufficientProduce_AndReleasesFirstItem()
        {
            produce.Setup(p => p.ReduceStock(2, 3m))
                   .Throws(new InsufficientProduceException("Only 1 kg of Tomato is listed; 3 kg was requested."));

            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2), 3m));

            Assert.That(() => { CreateService().ConfirmOrder(order); }, Throws.TypeOf<InsufficientProduceException>()
                .With.Message.EqualTo("Only 1 kg of Tomato is listed; 3 kg was requested."));

            produce.Verify(p => p.RestoreStock(1, 5m), Times.Once);
            Assert.That(order.Status, Is.EqualTo("Placed"));
        }

        // ---------- TC10: stock reserved once per item, and the order is saved ----------

        [Test]
        [Property("TestCase", "TC10")]
        public void ConfirmOrder_ReservesStockExactlyOncePerItem_AndReleasesNothing()
        {
            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2), 3m),
                TestData.MakeItem(TestData.MakeRice(id: 3), 7m));

            CreateService().ConfirmOrder(order);

            produce.Verify(p => p.ReduceStock(1, 5m), Times.Once);
            produce.Verify(p => p.ReduceStock(2, 3m), Times.Once);
            produce.Verify(p => p.ReduceStock(3, 7m), Times.Once);
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Exactly(3));
            produce.Verify(p => p.RestoreStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        [Property("TestCase", "TC10")]
        public void AddOrder_ValidOrder_InsertsOnce_AndReturnsNewId()
        {
            var rice = TestData.MakeRice(id: 1);
            produce.Setup(p => p.GetProduceById(1)).Returns(rice);
            orderDao.Setup(d => d.InsertOrder(It.IsAny<Order>())).Returns(7);
            var order = TestData.MakeOrder(TestData.MakeItem(rice, 5m));

            int id = CreateService().AddOrder(order);

            Assert.That(id, Is.EqualTo(7));
            orderDao.Verify(d => d.InsertOrder(order), Times.Once);
        }
    }
}