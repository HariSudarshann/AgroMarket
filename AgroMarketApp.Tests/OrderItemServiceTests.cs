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
    public class OrderItemServiceTests
    {
        private Mock<IOrderItemDao> orderItemDao;
        private Mock<IProduceService> produceService;

        [SetUp]
        public void SetUp()
        {
            orderItemDao = new Mock<IOrderItemDao>();
            produceService = new Mock<IProduceService>();
        }

        private OrderItemService CreateService() => new OrderItemService(orderItemDao.Object, produceService.Object);

        // Asking for more than the listed stock raises the exception, and the item is not saved.
        [Test]
        [Property("TestCase", "TC02")]
        public void AddOrderItem_MoreThanStock_RaisesInsufficientProduceException_AndNotSaved()
        {
            produceService.Setup(p => p.GetProduceById(1)).Returns(TestData.MakeRice(id: 1, qty: 10m));
            var item = new OrderItem { OrderID = 1, Produce = TestData.MakeRice(id: 1, qty: 10m), QuantityKg = 11m };

            Assert.That(() => { CreateService().AddOrderItem(item); }, Throws.TypeOf<InsufficientProduceException>());
            orderItemDao.Verify(d => d.AddOrderItem(It.IsAny<OrderItem>()), Times.Never);
        }

        // Subtotal = quantity x price: 2 kg x INR 50 = INR 100.
        [Test]
        public void GetSubtotal_ReturnsQuantityTimesPrice()
        {
            orderItemDao.Setup(d => d.GetOrderItemById(5))
                        .Returns(new OrderItem(5, 1, TestData.MakeRice(id: 1, price: 50m), 2m));

            Money total = CreateService().GetSubtotal(5);

            Assert.That(total.Amount, Is.EqualTo(100m));
        }
    }
}