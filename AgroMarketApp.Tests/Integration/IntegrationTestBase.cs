using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Services;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Integration
{
    public abstract class IntegrationTestBase
    {
        private const string CleanupSql = @"
            DELETE FROM OrderItem
             WHERE OrderID IN (SELECT OrderID FROM [Order] WHERE BuyerID IN (SELECT BuyerID FROM Buyer WHERE BusinessName LIKE 'TEST[_]%'))
                OR ProduceID IN (SELECT ProduceID FROM Produce WHERE CropName LIKE 'TEST[_]%'
                                 OR FarmID IN (SELECT FarmID FROM Farm WHERE FarmName LIKE 'TEST[_]%'));
            DELETE FROM [Order] WHERE BuyerID IN (SELECT BuyerID FROM Buyer WHERE BusinessName LIKE 'TEST[_]%');
            DELETE FROM DeliveryRoute
             WHERE BuyerID IN (SELECT BuyerID FROM Buyer WHERE BusinessName LIKE 'TEST[_]%')
                OR FarmID IN (SELECT FarmID FROM Farm WHERE FarmName LIKE 'TEST[_]%');
            DELETE FROM Produce
             WHERE CropName LIKE 'TEST[_]%' OR FarmID IN (SELECT FarmID FROM Farm WHERE FarmName LIKE 'TEST[_]%');
            DELETE FROM Farm WHERE FarmName LIKE 'TEST[_]%';
            DELETE FROM Buyer WHERE BusinessName LIKE 'TEST[_]%';";

        [OneTimeSetUp]
        public void RequireTestDatabase()
        {
            try
            {
                new DatabaseContext(DBConnection.GetConnection()).ExecuteScalar("SELECT 1");
            }
            catch (Exception ex)
            {
                Assert.Ignore($"Test database not reachable. Check the test appsettings.json. Details: {ex.Message}");
            }
        }

        [TearDown]
        public void RemoveTestRows()
        {
            new DatabaseContext(DBConnection.GetConnection()).Execute(CleanupSql);
        }

        protected static string UniqueName(string prefix) => $"TEST_{prefix}_{Guid.NewGuid():N}";

        // The real OrderService, built from the real DAO classes.
        protected static OrderService NewOrderService() =>
            new OrderService(new ProduceService(), new DeliveryRouteService());

        protected static BuyerService NewBuyerService() => new BuyerService(NewOrderService());

        protected static Farm CreateFarm()
        {
            var farm = new Farm { FarmName = UniqueName("Farm"), Region = "TEST", OwnerName = "Tester" };
            new FarmService().AddFarm(farm);
            return farm;
        }

        protected static Buyer CreateBuyer()
        {
            var buyer = new Buyer { BusinessName = UniqueName("Buyer"), ContactEmail = "test@test.in", City = "TEST" };
            NewBuyerService().AddBuyer(buyer);
            return buyer;
        }

        protected static Produce CreateProduce(int farmId, decimal qty, int bestBeforeDays = 200, int harvestDaysAgo = 5)
        {
            var produce = ProduceFactory.Create(0, farmId, UniqueName("Crop"), qty, 10m,
                                                DateTime.Today.AddDays(-harvestDaysAgo),
                                                DateTime.Today.AddDays(bestBeforeDays));
            new ProduceService().AddProduce(produce);
            return produce;
        }

        // AttachItem skips the in-memory rules, so AddOrder (the database path) does the checking.
        protected static int SaveOrder(Buyer buyer, params (Produce Produce, decimal Kg)[] lines)
        {
            var order = new Order { Buyer = buyer, OrderDate = DateTime.Today };
            foreach (var line in lines)
            {
                order.AttachItem(new OrderItem { Produce = line.Produce, QuantityKg = line.Kg });
            }
            return NewOrderService().AddOrder(order);
        }

        protected static int CountOrders(int buyerId) =>
            Convert.ToInt32(new DatabaseContext(DBConnection.GetConnection()).ExecuteScalar(
                "SELECT COUNT(*) FROM [Order] WHERE BuyerID = @BuyerID",
                new SqlParameter("@BuyerID", buyerId)));
    }
}
