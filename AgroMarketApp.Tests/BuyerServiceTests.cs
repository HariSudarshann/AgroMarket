using AgroMarketApp.Dao;
using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using Moq;
using NUnit.Framework;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class BuyerServiceTests
    {
        private Mock<IBuyerDao> buyerDao;
        private Mock<IOrderService> orderService;

        [SetUp]
        public void SetUp()
        {
            buyerDao = new Mock<IBuyerDao>();
            orderService = new Mock<IOrderService>();
        }

        private BuyerService CreateService() => new BuyerService(buyerDao.Object, orderService.Object);

        // TC07: a missing buyer raises the exception with the exact message.
        [Test]
        [Property("TestCase", "TC07")]
        public void GetBuyerById_NotFound_RaisesBuyerNotFoundException_WithExactMessage()
        {
            buyerDao.Setup(d => d.GetBuyerById(5)).Returns((Buyer)null);

            Assert.That(() => { CreateService().GetBuyerById(5); }, Throws.TypeOf<BuyerNotFoundException>()
                .With.Message.EqualTo("Buyer with ID 5 was not found."));
        }

        // TC07: a buyer that exists does not raise, and the same object is returned.
        [Test]
        [Property("TestCase", "TC07")]
        public void GetBuyerById_Found_DoesNotRaise_AndReturnsSameBuyer()
        {
            var buyer = TestData.MakeBuyer(5);
            buyerDao.Setup(d => d.GetBuyerById(5)).Returns(buyer);
            Buyer result = null;

            Assert.That(() => { result = CreateService().GetBuyerById(5); }, Throws.Nothing);
            Assert.That(result, Is.SameAs(buyer));
        }

        // TC07 in the order flow: an unknown buyer stops the order before anything is saved.
        [Test]
        [Property("TestCase", "TC07")]
        public void PlaceOrder_UnknownBuyer_RaisesBuyerNotFoundException_AndNoOrderIsSaved()
        {
            buyerDao.Setup(d => d.GetBuyerById(99)).Returns((Buyer)null);
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer(99) };

            Assert.That(() => { CreateService().PlaceOrder(order); }, Throws.TypeOf<BuyerNotFoundException>());
            orderService.Verify(o => o.AddOrder(It.IsAny<Order>()), Times.Never);
        }
    }
}