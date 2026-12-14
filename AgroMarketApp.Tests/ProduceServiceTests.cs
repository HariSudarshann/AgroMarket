using AgroMarketApp.Dao;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class ProduceServiceTests
    {
        private Mock<IProduceDao> produceDao;

        [SetUp]
        public void SetUp() => produceDao = new Mock<IProduceDao>();

        private ProduceService CreateService() => new ProduceService(produceDao.Object);

        // TC02: enough stock, one conditional update.
        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_EnoughStock_WritesOnce()
        {
            produceDao.Setup(d => d.GetProduceById(1)).Returns(TestData.MakeRice(id: 1, qty: 10m));
            produceDao.Setup(d => d.TryReduceStock(1, 10m, 4m)).Returns(true);

            Assert.That(() => { CreateService().ReduceStock(1, 4m); }, Throws.Nothing);
            produceDao.Verify(d => d.TryReduceStock(1, 10m, 4m), Times.Once);
        }

        // TC02: not enough stock raises with the exact message, and nothing is written.
        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_NotEnoughStock_RaisesWithExactMessage_AndNothingIsWritten()
        {
            produceDao.Setup(d => d.GetProduceById(1)).Returns(TestData.MakeRice(id: 1, qty: 10m));

            Assert.That(() => { CreateService().ReduceStock(1, 11m); }, Throws.TypeOf<InsufficientProduceException>()
                .With.Message.EqualTo("Only 10 kg of Rice is listed; 11 kg requested."));
            produceDao.Verify(d => d.TryReduceStock(It.IsAny<int>(), It.IsAny<decimal>(), It.IsAny<decimal>()),
                              Times.Never);
        }

        // TC06: the first update finds the stock already changed, so the service reads again and retries.
        [Test]
        [Property("TestCase", "TC06")]
        public void ReduceStock_ConflictThenSuccess_ReadsAgainAndRetries()
        {
            produceDao.Setup(d => d.GetProduceById(1)).Returns(TestData.MakeRice(id: 1, qty: 10m));
            produceDao.SetupSequence(d => d.TryReduceStock(1, 10m, 4m))
                      .Returns(false)
                      .Returns(true);

            Assert.That(() => { CreateService().ReduceStock(1, 4m); }, Throws.Nothing);
            produceDao.Verify(d => d.TryReduceStock(1, 10m, 4m), Times.Exactly(2));
        }

        // TC06: every update conflicts, so the service gives up after 3 tries.
        [Test]
        [Property("TestCase", "TC06")]
        public void ReduceStock_ConflictOnEveryAttempt_RaisesStockReservationConflictException()
        {
            produceDao.Setup(d => d.GetProduceById(1)).Returns(TestData.MakeRice(id: 1, qty: 10m));
            produceDao.Setup(d => d.TryReduceStock(1, 10m, 4m)).Returns(false);

            Assert.That(() => { CreateService().ReduceStock(1, 4m); }, Throws.TypeOf<StockReservationConflictException>());
            produceDao.Verify(d => d.TryReduceStock(1, 10m, 4m), Times.Exactly(3));
        }

        // Zero or negative quantity is rejected before the database is touched.
        [TestCase(0)]
        [TestCase(-5)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_ZeroOrNegative_RaisesArgumentOutOfRangeException(int kg)
        {
            Assert.That(() => { CreateService().ReduceStock(1, kg); }, Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}