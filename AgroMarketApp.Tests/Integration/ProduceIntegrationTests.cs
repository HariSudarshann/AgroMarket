using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests.Integration
{
    [TestFixture]
    [Category("Integration")]
    public class ProduceIntegrationTests : IntegrationTestBase
    {
        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_MoreThanListed_RaisesInsufficientProduceException_AndStockIsUnchanged()
        {
            var farm = CreateFarm();
            var produce = CreateProduce(farm.FarmID, 10m);
            var service = new ProduceService();

            Assert.That(() => service.ReduceStock(produce.ProduceID, 11m),
                        Throws.TypeOf<InsufficientProduceException>()
                              .With.Message.Contains("is listed; 11 kg requested."));
            Assert.That(service.GetProduceById(produce.ProduceID).QuantityKg, Is.EqualTo(10m));
        }

        [TestCase(10, false)]
        [TestCase(11, true)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_BoundaryInDatabase_RaisesOnlyWhenOverStock(int kg, bool shouldRaise)
        {
            var farm = CreateFarm();
            var produce = CreateProduce(farm.FarmID, 10m);
            var service = new ProduceService();
            Constraint expected = shouldRaise ? Throws.TypeOf<InsufficientProduceException>() : Throws.Nothing;

            Assert.That(() => service.ReduceStock(produce.ProduceID, kg), expected);
        }
    }
}
