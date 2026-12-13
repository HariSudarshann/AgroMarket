using AgroMarketApp.Entity;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;


namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class ProduceSubtypeTests
    {
        [Test]
        public void Perishable_NearExpiry_GetsTwentyPercentDiscount()
        {
            Assert.That(TestData.MakeTomato(price: 100m, bestBeforeInDays: 1).CalculateSalePrice(), Is.EqualTo(80m));
        }

        [Test]
        public void Perishable_FarFromExpiry_KeepsFullPrice()
        {
            Assert.That(TestData.MakeTomato(price: 100m, bestBeforeInDays: 30).CalculateSalePrice(), Is.EqualTo(100m));
        }

        [Test]
        public void NonPerishable_AlwaysSellsAtFullPrice()
        {
            Assert.That(TestData.MakeRice(price: 50m).CalculateSalePrice(), Is.EqualTo(50m));
        }

        // Polymorphism: one loop over the base type, no type checks.
        [Test]
        public void CalculateSalePrice_LoopOverBaseType_AppliesEachSubtypeRule()
        {
            var items = new List<Produce>
            {
                TestData.MakeRice(price: 50m),
                TestData.MakeTomato(price: 100m, bestBeforeInDays: 1)
            };

            decimal total = 0m;
            foreach (var p in items) total += p.CalculateSalePrice();

            Assert.That(total, Is.EqualTo(130m));
        }

        [Test]
        public void Perishable_ImplementsIDiscountable()
        {
            Assert.That(TestData.MakeTomato(), Is.InstanceOf<IDiscountable>());
        }
    }
}
