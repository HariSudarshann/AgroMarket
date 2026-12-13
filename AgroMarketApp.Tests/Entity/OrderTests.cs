using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class OrderTests
    {
        [Test]
        [Property("TestCase", "TC03")]
        public void Confirm_NoItems_RaisesEmptyOrderException()
        {
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => order.Confirm(), Throws.TypeOf<EmptyOrderException>()
                .With.Message.EqualTo("Cannot confirm an order with zero items."));
        }

        [Test]
        [Property("TestCase", "TC03")]
        public void Confirm_WithItems_DoesNotRaise_AndSetsStatusConfirmed()
        {
            var order = TestData.MakeOrder(TestData.MakeItem(TestData.MakeRice(), 5m));

            Assert.That(() => order.Confirm(), Throws.Nothing);
            Assert.That(order.Status, Is.EqualTo("Confirmed"));
        }

        [Test]
        [Property("TestCase", "TC04")]
        public void AddItem_ExpiredProduce_RaisesProduceExpiredException_AndItemIsNotAdded()
        {
            var expired = new NonPerishable(9, 1, "Spinach", 10m, 20m,
                                            DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };

            Assert.That(() => order.AddItem(TestData.MakeItem(expired, 1m)),
                        Throws.TypeOf<ProduceExpiredException>()
                              .With.Message.EqualTo("Spinach is already past its best-before date."));
            Assert.That(order.Items, Is.Empty);
        }

        [TestCase(-1, true)]
        [TestCase(0, false)]
        [TestCase(1, false)]
        [Property("TestCase", "TC04")]
        public void AddItem_ExpiryBoundary_RaisesOnlyAfterBestBeforeDate(int daysFromToday, bool shouldRaise)
        {
            var produce = new NonPerishable(9, 1, "Beans", 10m, 20m,
                                            DateTime.Today.AddDays(-5), DateTime.Today.AddDays(daysFromToday));
            var order = new Order { OrderID = 1, Buyer = TestData.MakeBuyer() };
            Constraint expected = shouldRaise ? Throws.TypeOf<ProduceExpiredException>() : Throws.Nothing;

            Assert.That(() => order.AddItem(TestData.MakeItem(produce, 1m)), expected);
        }

        [Test]
        public void CalculateTotal_SumsItems_IncludingNearExpiryDiscount()
        {
            var order = TestData.MakeOrder(
                TestData.MakeItem(TestData.MakeRice(price: 50m), 2m),                           // 2 x 50 = 100
                TestData.MakeItem(TestData.MakeTomato(price: 40m, bestBeforeInDays: 2), 10m));  // 10 x 32 = 320

            var total = order.CalculateTotal();

            Assert.That(total.Amount, Is.EqualTo(420m));
            Assert.That(order.TotalAmount, Is.EqualTo(420m));
        }
    }
}
