using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests
{
    [TestFixture]
    [Category("Unit")]
    public class OrderTests
    {
        // TC03: confirming an empty order raises the exception with the exact message.
        [Test]
        [Property("TestCase", "TC03")]
        public void Confirm_NoItems_RaisesEmptyOrderException_WithExactMessage()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { order.Confirm(); }, Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("Cannot confirm an order with zero items."));
        }

        // TC04: expired produce raises the exception, and the item is not added.
        [Test]
        [Property("TestCase", "TC04")]
        public void AddItem_ExpiredProduce_RaisesProduceExpiredException_AndItemIsNotAdded()
        {
            var expired = new NonPerishable(9, 1, "Spinach", 10m, 20m,
                                            DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => { order.AddItem(TestData.MakeItem(expired, 1m)); },
                        Throws.TypeOf<ProduceExpiredException>()
                              .With.Message.EqualTo("Spinach is already past its best-before date."));
            Assert.That(order.Items, Is.Empty);
        }

        // TC04 (boundary): yesterday raises, today does not.
        [TestCase(-1, true)]
        [TestCase(0, false)]
        [Property("TestCase", "TC04")]
        public void AddItem_ExpiryBoundary_RaisesOnlyAfterBestBeforeDate(int daysFromToday, bool shouldRaise)
        {
            var produce = new NonPerishable(9, 1, "Beans", 10m, 20m,
                                            DateTime.Today.AddDays(-5), DateTime.Today.AddDays(daysFromToday));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };
            Constraint expected = shouldRaise ? Throws.TypeOf<ProduceExpiredException>() : Throws.Nothing;

            Assert.That(() => { order.AddItem(TestData.MakeItem(produce, 1m)); }, expected);
        }

        // Total: 2 x 50 (rice) + 10 x 32 (tomato, 20% off near expiry) = 420.
        [Test]
        public void CalculateTotal_SumsItems_IncludingNearExpiryDiscount()
        {
            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(price: 50m), 2m),
                TestData.MakeItem(TestData.MakeTomato(price: 40m, bestBeforeInDays: 2), 10m));

            var total = order.CalculateTotal();

            Assert.That(total.Amount, Is.EqualTo(420m));
            Assert.That(order.TotalAmount, Is.EqualTo(420m));
        }
    }
}