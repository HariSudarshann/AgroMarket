using AgroMarketApp.Entity;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class DeliveryRouteTests
    {
        [Test]
        public void EstimateDeliveryWindow_UsesDepartureTime_AndFifteenPercentBuffer()
        {
            var route = new DeliveryRoute(1, new Farm(1, "Green", "Coimbatore", "Ravi"),
                                          TestData.MakeBuyer(), 45m, 2m);
            var departure = new DateTime(2026, 12, 1, 8, 0, 0);

            var window = route.EstimateDeliveryWindow(departure);

            Assert.That(window.Earliest, Is.EqualTo(new DateTime(2026, 12, 1, 10, 0, 0)));
            Assert.That(window.Latest - window.Earliest, Is.EqualTo(TimeSpan.FromMinutes(18)));
        }

        [Test]
        public void Constructor_ZeroDistance_RaisesArgumentOutOfRangeException()
        {
            var farm = new Farm(1, "Green", "Coimbatore", "Ravi");

            Assert.That(() => { new DeliveryRoute(1, farm, TestData.MakeBuyer(), 0m, 2m); },
                        Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
