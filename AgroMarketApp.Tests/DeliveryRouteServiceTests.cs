using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class DeliveryRouteServiceTests
    {
        private Mock<IDeliveryRouteDao> routeDao;

        [SetUp]
        public void SetUp() => routeDao = new Mock<IDeliveryRouteDao>();

        private DeliveryRouteService CreateService() => new DeliveryRouteService(routeDao.Object);

        // An unknown route ID raises ArgumentException with the exact message.
        [Test]
        public void EstimateDeliveryWindow_UnknownRoute_RaisesArgumentException_WithExactMessage()
        {
            routeDao.Setup(d => d.GetDeliveryRouteById(99)).Returns((DeliveryRoute)null);

            Assert.That(() => { CreateService().EstimateDeliveryWindow(99); }, Throws.TypeOf<ArgumentException>()
                .With.Message.EqualTo("Delivery route 99 was not found."));
        }

        // Known route: earliest = departure + 2 h; latest = earliest + 15% of 2 h (18 minutes).
        [Test]
        public void EstimateDeliveryWindow_KnownRoute_UsesDepartureTime_AndFifteenPercentBuffer()
        {
            var route = new DeliveryRoute(1, new Farm(1, "Green", "Coimbatore", "Ravi"),
                                          TestData.MakeBuyer(), 45m, 2m);
            routeDao.Setup(d => d.GetDeliveryRouteById(1)).Returns(route);

            var window = CreateService().EstimateDeliveryWindow(1, new DateTime(2026, 12, 1, 8, 0, 0));

            Assert.That(window.Earliest, Is.EqualTo(new DateTime(2026, 12, 1, 10, 0, 0)));
            Assert.That(window.Latest - window.Earliest, Is.EqualTo(TimeSpan.FromMinutes(18)).Within(TimeSpan.FromSeconds(1)));
        }
    }
}