using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Dao
{
    [TestFixture]
    [Category("Unit")]
    public class ReportGeneratorTests
    {
        private readonly ReportGenerator reports = new ReportGenerator();

        // AttachItem skips stock rules, so these tests only check the report logic.
        private static Order OrderOn(int id, DateTime date, params Produce[] produce)
        {
            var order = new Order { OrderID = id, Buyer = TestData.MakeBuyer(), OrderDate = date };
            foreach (var p in produce) order.AttachItem(TestData.MakeItem(p, 1m));
            return order;
        }

        // ---------- TC08: near expiry ----------

        [Test]
        [Property("TestCase", "TC08")]
        public void GetPerishablesNearExpiry_IncludesTodayAndThreshold_ExcludesOutsideAndExpired()
        {
            var list = new List<Produce>
            {
                TestData.MakeListing("Today", bestBeforeDays: 0),
                TestData.MakeListing("OnThreshold", bestBeforeDays: 3),
                TestData.MakeListing("Outside", bestBeforeDays: 4),
                TestData.MakeListing("Expired", bestBeforeDays: -1)
            };

            var result = reports.GetPerishablesNearExpiry(list, 3);

            Assert.That(result.Select(p => p.CropName), Is.EqualTo(new[] { "Today", "OnThreshold" }));
        }

        [Test]
        [Property("TestCase", "TC08")]
        public void GetPerishablesNearExpiry_EmptyOrNullInput_ReturnsEmpty()
        {
            Assert.That(reports.GetPerishablesNearExpiry(new List<Produce>(), 3), Is.Empty);
            Assert.That(reports.GetPerishablesNearExpiry(null, 3), Is.Empty);
        }

        // ---------- TC08: low stock ----------

        [Test]
        [Property("TestCase", "TC08")]
        public void GetLowStockListings_ReturnsOnlyValuesStrictlyBelowThreshold()
        {
            var list = new List<Produce>
            {
                TestData.MakeListing("Below", qty: 9m),
                TestData.MakeListing("OnThreshold", qty: 10m),
                TestData.MakeListing("Above", qty: 11m)
            };

            var result = reports.GetLowStockListings(list, 10m);

            Assert.That(result.Select(p => p.CropName), Is.EqualTo(new[] { "Below" }));
        }

        [Test]
        [Property("TestCase", "TC08")]
        public void GetLowStockListings_EmptyInput_ReturnsEmpty()
        {
            Assert.That(reports.GetLowStockListings(new List<Produce>(), 10m), Is.Empty);
        }

        // ---------- TC08: monthly volume by region ----------

        [Test]
        [Property("TestCase", "TC08")]
        public void GetMonthlyOrderVolumeByRegion_CountsEachOrderOncePerRegionAndMonth()
        {
            var lookup = new Dictionary<int, string> { [1] = "Coimbatore", [2] = "Chennai" };
            var orders = new List<Order>
            {
                OrderOn(1, new DateTime(2026, 1, 10),
                        TestData.MakeListing("A", farmId: 1), TestData.MakeListing("B", farmId: 1)),
                OrderOn(2, new DateTime(2026, 1, 20), TestData.MakeListing("C", farmId: 2)),
                OrderOn(3, new DateTime(2026, 2, 5), TestData.MakeListing("D", farmId: 1))
            };

            var result = reports.GetMonthlyOrderVolumeByRegion(orders, lookup);

            Assert.That(result.Select(r => $"{r.Region} {r.Year}-{r.Month:D2}: {r.OrderCount}"),
                        Is.EqualTo(new[]
                        {
                            "Chennai 2026-01: 1",
                            "Coimbatore 2026-01: 1",
                            "Coimbatore 2026-02: 1"
                        }));
        }

        // ---------- TC09: top selling crops ----------

        [Test]
        [Property("TestCase", "TC09")]
        public void GetTopSellingCrops_TopNLargerThanData_IsSortedDescending()
        {
            var items = new List<OrderItem>
            {
                TestData.MakeItem(TestData.MakeListing("Tomato"), 3m),
                TestData.MakeItem(TestData.MakeListing("Rice"), 5m),
                TestData.MakeItem(TestData.MakeListing("Tomato"), 4m)
            };

            var result = reports.GetTopSellingCrops(items, 10);

            Assert.That(result.Select(r => r.CropName), Is.EqualTo(new[] { "Tomato", "Rice" }));
            Assert.That(result.Select(r => r.TotalKg), Is.EqualTo(new[] { 7m, 5m }));
        }

        [Test]
        [Property("TestCase", "TC09")]
        public void GetTopSellingCrops_TopNZero_ReturnsEmpty()
        {
            var items = new List<OrderItem> { TestData.MakeItem(TestData.MakeListing("Rice"), 1m) };

            Assert.That(reports.GetTopSellingCrops(items, 0), Is.Empty);
        }

        // ---------- TC09: most profitable farms ----------

        [Test]
        [Property("TestCase", "TC09")]
        public void GetMostProfitableFarms_TopNLargerThanData_IsSortedDescending()
        {
            var farm1Order = OrderOn(1, DateTime.Today, TestData.MakeListing("Rice", farmId: 1, price: 10m));

            var farm2Order = new Order { OrderID = 2, Buyer = TestData.MakeBuyer(), OrderDate = DateTime.Today };
            farm2Order.AttachItem(TestData.MakeItem(TestData.MakeListing("Tomato", farmId: 2, price: 10m), 9m));

            var result = reports.GetMostProfitableFarms(new List<Order> { farm1Order, farm2Order }, 10);

            Assert.That(result.Select(r => r.FarmID), Is.EqualTo(new[] { 2, 1 }));
            Assert.That(result.Select(r => r.Revenue), Is.EqualTo(new[] { 90m, 10m }));
        }

        [Test]
        [Property("TestCase", "TC09")]
        public void GetMostProfitableFarms_TopNZero_ReturnsEmpty()
        {
            var order = OrderOn(1, DateTime.Today, TestData.MakeListing("Rice"));

            Assert.That(reports.GetMostProfitableFarms(new List<Order> { order }, 0), Is.Empty);
        }

        [Test]
        [Property("TestCase", "TC09")]
        public void GetFrequentBuyers_KeepsOnlyBuyersWithMoreOrdersThanMinimum()
        {
            var buyer1 = TestData.MakeBuyer(1);
            var buyer2 = TestData.MakeBuyer(2);
            var orders = new List<Order>
            {
                new Order { OrderID = 1, Buyer = buyer1 },
                new Order { OrderID = 2, Buyer = buyer1 },
                new Order { OrderID = 3, Buyer = buyer1 },
                new Order { OrderID = 4, Buyer = buyer2 }
            };

            var result = reports.GetFrequentBuyers(orders, 1);

            Assert.That(result.Select(r => r.Buyer.BuyerID), Is.EqualTo(new[] { 1 }));
            Assert.That(result.Select(r => r.OrderCount), Is.EqualTo(new[] { 3 }));
        }
    }
}
