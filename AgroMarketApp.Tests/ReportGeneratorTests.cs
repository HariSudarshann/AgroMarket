using AgroMarketApp.Entity;
using AgroMarketApp.Services;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class ReportGeneratorTests
    {
        private readonly ReportGenerator reports = new ReportGenerator();

        // TC08: includes today and the threshold day, excludes the day after and expired stock.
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

        // TC08: low stock is strictly below the threshold, so equal to the threshold is not low.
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

        // TC09: topN larger than the data returns everything, sorted by total kg, without error.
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

        // TC09: most profitable farms are sorted by revenue. Farm 2 earns 90, farm 1 earns 10.
        [Test]
        [Property("TestCase", "TC09")]
        public void GetMostProfitableFarms_TopNLargerThanData_IsSortedDescending()
        {
            var farm1Order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer(), OrderDate = DateTime.Today };
            farm1Order.AttachItem(TestData.MakeItem(TestData.MakeListing("Rice", farmId: 1, price: 10m), 1m));

            var farm2Order = new Order { OrderID = 2, Buyer = TestData.MakeBuyer(), OrderDate = DateTime.Today };
            farm2Order.AttachItem(TestData.MakeItem(TestData.MakeListing("Tomato", farmId: 2, price: 10m), 9m));

            var result = reports.GetMostProfitableFarms(new List<Order> { farm1Order, farm2Order }, 10);

            Assert.That(result.Select(r => r.FarmID), Is.EqualTo(new[] { 2, 1 }));
            Assert.That(result.Select(r => r.Revenue), Is.EqualTo(new[] { 90m, 10m }));
        }
    }
}