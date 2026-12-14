using AgroMarketApp.Services;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class ConcurrencyScenariosTests
    {
        // Farm 2 cannot supply 5 kg, so the 5 kg reserved at farm 1 must be given back.
        [Test]
        [Property("TestCase", "TC06")]
        public async Task ParallelFulfilment_OneFarmFails_RollsBackReservedStock()
        {
            var stock = new Dictionary<int, decimal> { [1] = 10m, [2] = 2m };
            var requests = new Dictionary<int, decimal> { [1] = 5m, [2] = 5m };

            var log = await new ConcurrencyScenarios().ParallelMultiFarmFulfillmentAsync(stock, requests);

            Assert.That(stock[1], Is.EqualTo(10m));
            Assert.That(stock[2], Is.EqualTo(2m));
            Assert.That(log.Any(line => line.Contains("rolled back")), Is.True);
        }
    }
}