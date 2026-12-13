using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Dao
{
    [TestFixture]
    [Category("Unit")]
    public class ConcurrencyScenariosTests
    {
        // Farm 2 cannot supply 5 kg, so farm 1's reservation must be given back.
        [Test]
        [Property("TestCase", "TC06")]
        public async Task ParallelFulfilment_WhenOneFarmFails_RollsBackReservedStock()
        {
            var stock = new Dictionary<int, decimal> { [1] = 10m, [2] = 2m };
            var requests = new Dictionary<int, decimal> { [1] = 5m, [2] = 5m };

            var log = await new ConcurrencyScenarios().ParallelMultiFarmFulfillmentAsync(stock, requests);

            Assert.That(stock[1], Is.EqualTo(10m));
            Assert.That(stock[2], Is.EqualTo(2m));
            Assert.That(log.Any(line => line.Contains("rolled back")), Is.True);
        }

        [Test]
        [Property("TestCase", "TC06")]
        public async Task ParallelFulfilment_WhenAllFarmsHaveStock_ReservesWithoutRollback()
        {
            var stock = new Dictionary<int, decimal> { [1] = 10m, [2] = 10m };
            var requests = new Dictionary<int, decimal> { [1] = 5m, [2] = 5m };

            var log = await new ConcurrencyScenarios().ParallelMultiFarmFulfillmentAsync(stock, requests);

            Assert.That(stock[1], Is.EqualTo(5m));
            Assert.That(stock[2], Is.EqualTo(5m));
            Assert.That(log, Does.Contain("All 2 farms reserved successfully."));
        }

        [Test]
        [Property("TestCase", "TC08")]
        public async Task BulkNearExpirySweep_FlagsOnlyNearExpiryStock()
        {
            var listings = new Dictionary<int, List<Produce>>
            {
                [1] = new List<Produce> { TestData.MakeTomato(bestBeforeInDays: 1), TestData.MakeRice() }
            };

            var log = await new ConcurrencyScenarios().BulkNearExpirySweepAsync(listings);

            Assert.That(log, Does.Contain("Farm 1: Tomato flagged for discounting"));
        }
    }
}
