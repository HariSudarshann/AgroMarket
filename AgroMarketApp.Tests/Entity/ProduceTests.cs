using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class ProduceTests
    {
        private static NonPerishable Build(int qty = 10, int price = 10, int bestBeforeFromHarvest = 30)
        {
            var harvest = DateTime.Today.AddDays(-10);
            return new NonPerishable(1, 1, "Rice", qty, price, harvest, harvest.AddDays(bestBeforeFromHarvest));
        }

        [TestCase(-1, 10, 30)]
        [TestCase(10, -1, 30)]
        [TestCase(10, 10, -1)]
        [Property("TestCase", "TC01")]
        public void Constructor_InvalidListing_RaisesInvalidListingException(int qty, int price, int bestBeforeFromHarvest)
        {
            Assert.That(() => { Build(qty, price, bestBeforeFromHarvest); },
                        Throws.TypeOf<InvalidListingException>());
        }

        [Test]
        [Property("TestCase", "TC01")]
        public void Constructor_NegativeQuantity_HasExactMessage()
        {
            Assert.That(() => { Build(qty: -1); }, Throws.TypeOf<InvalidListingException>()
                .With.Message.EqualTo("QuantityKg can never be negative."));
        }

        [TestCase(0)]
        [TestCase(1)]
        [TestCase(1000)]
        [Property("TestCase", "TC01")]
        public void Constructor_ValidQuantity_DoesNotRaise(int qty)
        {
            Assert.That(() => { Build(qty); }, Throws.Nothing);
        }

        [TestCase(0)]
        [TestCase(1)]
        [Property("TestCase", "TC01")]
        public void Constructor_BestBeforeOnOrAfterHarvest_DoesNotRaise(int bestBeforeFromHarvest)
        {
            Assert.That(() => { Build(bestBeforeFromHarvest: bestBeforeFromHarvest); }, Throws.Nothing);
        }

        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_MoreThanListed_RaisesInsufficientProduceException()
        {
            var rice = Build(qty: 10);

            Assert.That(() => rice.ReduceStock(11m), Throws.TypeOf<InsufficientProduceException>());
        }

        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_MoreThanListed_HasExactMessageAndLeavesStockUnchanged()
        {
            var rice = Build(qty: 10);

            Assert.That(() => rice.ReduceStock(11m), Throws.TypeOf<InsufficientProduceException>()
                .With.Message.EqualTo("Only 10 kg of Rice is listed; 11 kg was requested."));
            Assert.That(rice.QuantityKg, Is.EqualTo(10m));
        }

        [TestCase(10, false)]
        [TestCase(11, true)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_BoundaryAroundListedQuantity_RaisesOnlyWhenOverStock(int kg, bool shouldRaise)
        {
            var rice = Build(qty: 10);
            Constraint expected = shouldRaise ? Throws.TypeOf<InsufficientProduceException>() : Throws.Nothing;

            Assert.That(() => rice.ReduceStock(kg), expected);
        }

        [TestCase(1, 9)]
        [TestCase(10, 0)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_ValidReduction_DoesNotRaise_AndLeavesRemainder(int kg, int expectedLeft)
        {
            var rice = Build(qty: 10);

            Assert.That(() => rice.ReduceStock(kg), Throws.Nothing);
            Assert.That(rice.QuantityKg, Is.EqualTo((decimal)expectedLeft));
        }

        [TestCase(0)]
        [TestCase(-5)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_ZeroOrNegative_RaisesArgumentOutOfRangeException(int kg)
        {
            Assert.That(() => Build(qty: 10).ReduceStock(kg), Throws.TypeOf<ArgumentOutOfRangeException>());
        }
    }
}
