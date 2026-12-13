using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Integration
{
    [TestFixture]
    [Category("Integration")]
    public class OrderIntegrationTests : IntegrationTestBase
    {
        // ---------- TC03: empty order ----------

        [Test]
        [Property("TestCase", "TC03")]
        public void AddOrder_EmptyOrder_RaisesEmptyOrderException_AndNothingIsSaved()
        {
            var buyer = CreateBuyer();
            var order = new Order { Buyer = buyer, OrderDate = DateTime.Today };

            Assert.That(() => { NewOrderService().AddOrder(order); }, Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("An order must contain at least one item."));
            Assert.That(CountOrders(buyer.BuyerID), Is.EqualTo(0));
        }

        [Test]
        [Property("TestCase", "TC03")]
        public void AddOrder_OrderWithItems_DoesNotRaise_AndIsSaved()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var produce = CreateProduce(farm.FarmID, 100m);

            Assert.That(() => { SaveOrder(buyer, (produce, 5m)); }, Throws.Nothing);
            Assert.That(CountOrders(buyer.BuyerID), Is.EqualTo(1));
        }

        // ---------- TC04: expired produce ----------

        [Test]
        [Property("TestCase", "TC04")]
        public void AddOrder_ExpiredProduce_RaisesProduceExpiredException_AndNoOrderIsSaved()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var expired = CreateProduce(farm.FarmID, 10m, bestBeforeDays: -1, harvestDaysAgo: 20);

            Assert.That(() => { SaveOrder(buyer, (expired, 1m)); }, Throws.TypeOf<ProduceExpiredException>()
                .With.Message.Contains("already past its best-before date."));
            Assert.That(CountOrders(buyer.BuyerID), Is.EqualTo(0));
        }

        [Test]
        [Property("TestCase", "TC04")]
        public void AddOrder_FreshProduce_DoesNotRaise()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var fresh = CreateProduce(farm.FarmID, 10m);

            Assert.That(() => { SaveOrder(buyer, (fresh, 1m)); }, Throws.Nothing);
        }

        // ---------- TC05: no delivery route ----------

        [Test]
        [Property("TestCase", "TC05")]
        public void ConfirmOrder_NoRouteInDatabase_RaisesDeliveryRouteNotFoundException_AndHoldsOrder()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var produce = CreateProduce(farm.FarmID, 100m);
            int orderId = SaveOrder(buyer, (produce, 5m));
            var saved = NewOrderService().GetOrderById(orderId);

            Assert.That(() => NewOrderService().ConfirmOrder(saved),
                        Throws.TypeOf<DeliveryRouteNotFoundException>()
                              .With.Message.Contains("held pending logistics setup"));

            Assert.That(NewOrderService().GetOrderById(orderId).Status, Is.EqualTo("Placed"));
            Assert.That(new ProduceService().GetProduceById(produce.ProduceID).QuantityKg, Is.EqualTo(100m));
        }

        [Test]
        [Property("TestCase", "TC05")]
        public void RouteExists_ReturnsFalseUntilRouteIsCreated()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var routeService = new DeliveryRouteService();

            Assert.That(routeService.RouteExists(farm.FarmID, buyer.BuyerID), Is.False);

            routeService.AddDeliveryRoute(new DeliveryRoute
            {
                Farm = farm,
                Buyer = buyer,
                DistanceKm = 10m,
                EstimatedHours = 1m
            });

            Assert.That(routeService.RouteExists(farm.FarmID, buyer.BuyerID), Is.True);
        }

        // ---------- TC10: confirmed order reduces stock once and saves status ----------

        [Test]
        [Property("TestCase", "TC10")]
        public void ConfirmOrder_RouteExists_ReducesStockOnce_AndSavesConfirmedStatus()
        {
            var farm = CreateFarm();
            var buyer = CreateBuyer();
            var produce = CreateProduce(farm.FarmID, 100m);
            new DeliveryRouteService().AddDeliveryRoute(new DeliveryRoute
            {
                Farm = farm,
                Buyer = buyer,
                DistanceKm = 10m,
                EstimatedHours = 1m
            });
            int orderId = SaveOrder(buyer, (produce, 5m));
            var order = NewOrderService().GetOrderById(orderId);

            NewOrderService().ConfirmOrder(order);
            NewOrderService().UpdateOrder(order);

            Assert.That(new ProduceService().GetProduceById(produce.ProduceID).QuantityKg, Is.EqualTo(95m));
            Assert.That(NewOrderService().GetOrderById(orderId).Status, Is.EqualTo("Confirmed"));
        }
    }
}
