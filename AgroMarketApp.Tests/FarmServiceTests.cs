using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class FarmServiceTests
    {
        private Mock<IFarmDao> farmDao;
        private Mock<IProduceDao> produceDao;

        [SetUp]
        public void SetUp()
        {
            farmDao = new Mock<IFarmDao>();
            produceDao = new Mock<IProduceDao>();
        }

        private FarmService CreateService() => new FarmService(farmDao.Object, produceDao.Object);

        // Produce cannot be listed under a farm that does not exist.
        [Test]
        public void ListProduce_FarmDoesNotExist_RaisesArgumentException_AndNothingIsSaved()
        {
            farmDao.Setup(d => d.GetFarmById(9)).Returns((Farm)null);
            var rice = TestData.MakeRice(farmId: 9);

            Assert.That(() => { CreateService().ListProduce(rice); }, Throws.TypeOf<ArgumentException>()
                .With.Message.EqualTo("Farm 9 does not exist."));
            produceDao.Verify(d => d.AddProduce(It.IsAny<Produce>()), Times.Never);
        }

        // A valid listing is saved through the produce DAO, and the new ID is returned.
        [Test]
        public void ListProduce_FarmExists_SavesProduceAndReturnsNewId()
        {
            farmDao.Setup(d => d.GetFarmById(1)).Returns(new Farm(1, "Green", "Coimbatore", "Ravi"));
            produceDao.Setup(d => d.AddProduce(It.IsAny<Produce>())).Returns(5);
            var rice = TestData.MakeRice(farmId: 1);

            int id = CreateService().ListProduce(rice);

            Assert.That(id, Is.EqualTo(5));
            produceDao.Verify(d => d.AddProduce(rice), Times.Once);
        }
    }
}