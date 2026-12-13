using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;


namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class BuyerTests
    {
        [TestCase("")]
        [TestCase("invalid-email")]
        [TestCase("two@@signs.com")]
        public void ContactEmail_WithoutExactlyOneAt_RaisesArgumentException(string email)
        {
            Assert.That(() => { new Buyer(1, "Mart", email, "Chennai"); }, Throws.TypeOf<ArgumentException>()
                .With.Message.EqualTo("ContactEmail must contain a single '@'."));
        }

        [Test]
        public void ContactEmail_WithSingleAt_DoesNotRaise()
        {
            Assert.That(() => { new Buyer(1, "Mart", "a@b.com", "Chennai"); }, Throws.Nothing);
        }

        [Test]
        public void PlaceOrder_NoItems_RaisesEmptyOrderException()
        {
            var buyer = TestData.MakeBuyer();

            Assert.That(() => buyer.PlaceOrder(new Order { OrderID = 1 }),
                        Throws.TypeOf<EmptyOrderException>()
                              .With.Message.EqualTo("An order must contain at least one item."));
        }

        [Test]
        public void PlaceOrder_WithItems_DoesNotRaise_AndLinksOrderToBuyer()
        {
            var buyer = TestData.MakeBuyer();
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => buyer.PlaceOrder(order), Throws.Nothing);
            Assert.That(buyer.OrderHistory, Has.Count.EqualTo(1));
            Assert.That(order.Buyer, Is.SameAs(buyer));
        }
    }
}
