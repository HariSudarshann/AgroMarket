using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using AgroMarketApp.Tests.Helpers;
using Moq;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests.Services
{
    [TestFixture]
    [Category("Unit")]
    public class OrderServiceTests
    {
        private Mock<IProduceService> produce;
        private Mock<IDeliveryRouteService> routes;

        [SetUp]
        public void SetUp()
        {
            produce = new Mock<IProduceService>();
            routes = new Mock<IDeliveryRouteService>();

            // Happy path by default: every route exists.
            routes.Setup(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>())).Returns(true);
        }

        private OrderService CreateService(int maxAttempts = 3) =>
            new OrderService(produce.Object, routes.Object, maxAttempts, TimeSpan.Zero);

        // ---------- TC03: empty order ----------

        [Test]
        [Property("TestCase", "TC03")]
        public void ConfirmOrder_EmptyOrder_RaisesEmptyOrderException_BeforeAnyDaoCall()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("Order 1 has no items and cannot be confirmed."));

            routes.Verify(r => r.RouteExists(It.IsAny<int>(), It.IsAny<int>()), Times.Never);
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        [Property("TestCase", "TC03")]
        public void ConfirmOrder_OrderWithItems_DoesNotRaise()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.Nothing);
        }

        // ---------- TC05: no delivery route ----------

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_NoRouteForFarm_RaisesDeliveryRouteNotFoundException_WithHoldMessage()
        {
            routes.Setup(r => r.RouteExists(1, 1)).Returns(false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(farmId: 1), 5m));

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.TypeOf<DeliveryRouteNotFoundException>()
                .With.Message.Contains("Order is held pending logistics setup."));
        }

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_NoRoute_LeavesOrderPlaced_AndReservesNoStock()
        {
            routes.Setup(r => r.RouteExists(1, 1)).Returns(false);
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(farmId: 1), 5m));

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.TypeOf<DeliveryRouteNotFoundException>());

            Assert.That(order.Status, Is.EqualTo("Placed"));
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_SecondFarmHasNoRoute_RaisesException_EvenWhenFirstFarmIsFine()
        {
            routes.Setup(r => r.RouteExists(2, 1)).Returns(false);
            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1, farmId: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2, farmId: 2), 3m));

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.TypeOf<DeliveryRouteNotFoundException>());
            produce.Verify(p => p.ReduceStock(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never);
        }

        // ---------- TC06: stock conflict and retry ----------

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

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.Nothing);

            Assert.That(order.Status, Is.EqualTo("Confirmed"));
            produce.Verify(p => p.RestoreStock(1, 5m), Times.Once);          // first attempt undone
            produce.Verify(p => p.ReduceStock(1, 5m), Times.Exactly(2));     // reserved again on retry
        }

        [Test]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_ConflictOnEveryAttempt_RaisesConflictException_AndReleasesEachAttempt()
        {
            produce.Setup(p => p.ReduceStock(2, 3m)).Throws(new StockReservationConflictException("busy"));

            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(id: 1), 5m),
                TestData.MakeItem(TestData.MakeTomato(id: 2), 3m));

            Assert.That(() => CreateService(maxAttempts: 3).ConfirmOrder(order),
                        Throws.TypeOf<StockReservationConflictException>().With.Message.EqualTo("busy"));

            produce.Verify(p => p.RestoreStock(1, 5m), Times.Exactly(3));
            Assert.That(order.Status, Is.EqualTo("Placed"));
        }

        // Boundary with 3 attempts: 2 conflicts still confirm, 3 conflicts do not.
        [TestCase(2, true)]
        [TestCase(3, false)]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_RetryLimitBoundary_ConfirmsOnlyWhileAttemptsRemain(int conflictsBeforeSuccess, bool shouldConfirm)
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

            Assert.That(() => CreateService(maxAttempts: 3).ConfirmOrder(order), expected);
        }

        [Test]
        [Property("TestCase", "TC06")]
        public void ConfirmOrder_NoConflict_DoesNotRaise()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(id: 1), 5m));

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.Nothing);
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

            Assert.That(() => CreateService().ConfirmOrder(order), Throws.TypeOf<InsufficientProduceException>()
                .With.Message.EqualTo("Only 1 kg of Tomato is listed; 3 kg was requested."));

            produce.Verify(p => p.RestoreStock(1, 5m), Times.Once);
            Assert.That(order.Status, Is.EqualTo("Placed"));
        }

        // ---------- TC10: stock reserved once per item, status set ----------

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
        public void ConfirmOrder_ValidOrder_SetsStatusToConfirmed()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            CreateService().ConfirmOrder(order);

            Assert.That(order.Status, Is.EqualTo("Confirmed"));
        }
    }
}
