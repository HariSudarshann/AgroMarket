using AgroMarketApp.Entity;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class MoneyTests
    {
        [Test]
        public void Add_SameCurrency_ReturnsSum()
        {
            Assert.That(new Money(100m).Add(new Money(50.5m)).Amount, Is.EqualTo(150.5m));
        }

        [Test]
        public void Add_DoesNotChangeTheOriginal()
        {
            var original = new Money(100m);
            original.Add(new Money(50m));

            Assert.That(original.Amount, Is.EqualTo(100m));
        }

        [Test]
        public void Add_DifferentCurrency_RaisesInvalidOperationException()
        {
            var inr = new Money(100m, "INR");
            var usd = new Money(1m, "USD");

            Assert.That(() => { inr.Add(usd); }, Throws.TypeOf<InvalidOperationException>()
                .With.Message.EqualTo("Cannot add amounts in different currencies."));
        }
    }
}
