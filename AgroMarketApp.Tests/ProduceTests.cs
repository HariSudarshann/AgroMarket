using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using NUnit.Framework;
using NUnit.Framework.Constraints;

namespace AgroMarketApp.Tests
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

        // TC01 (data-driven): each row breaks one listing rule.
        [TestCase(-1, 10, 30)]     // negative quantity
        [TestCase(10, -1, 30)]     // negative price
        [TestCase(10, 10, -1)]     // best-before before harvest
        [Property("TestCase", "TC01")]
        public void Constructor_InvalidListing_RaisesInvalidListingException(int qty, int price, int bestBeforeFromHarvest)
        {
            Assert.That(() => { Build(qty, price, bestBeforeFromHarvest); },
                        Throws.TypeOf<InvalidListingException>());
        }

        // TC01: type and message together.
        [Test]
        [Property("TestCase", "TC01")]
        public void Constructor_NegativeQuantity_HasExactMessage()
        {
            Assert.That(() => { Build(qty: -1); }, Throws.TypeOf<InvalidListingException>()
                .With.Message.EqualTo("QuantityKg can never be negative."));
        }

        // TC02: type and message together, and stock is unchanged after the failure.
        [Test]
        [Property("TestCase", "TC02")]
        public void ReduceStock_MoreThanListed_HasExactMessage_AndStockUnchanged()
        {
            var rice = Build(qty: 10);

            Assert.That(() => { rice.ReduceStock(11m); }, Throws.TypeOf<InsufficientProduceException>()
                .With.Message.EqualTo("Only 10 kg of Rice is listed; 11 kg was requested."));
            Assert.That(rice.QuantityKg, Is.EqualTo(10m));
        }

        // TC02 (boundary): exactly the stock is allowed, one kg over is not.
        [TestCase(10, false)]
        [TestCase(11, true)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_Boundary_RaisesOnlyWhenOverStock(int kg, bool shouldRaise)
        {
            var rice = Build(qty: 10);
            Constraint expected = shouldRaise ? Throws.TypeOf<InsufficientProduceException>() : Throws.Nothing;

            Assert.That(() => { rice.ReduceStock(kg); }, expected);
        }

        // TC02: valid reductions do not raise and leave the correct remainder.
        [TestCase(1, 9)]
        [TestCase(10, 0)]
        [Property("TestCase", "TC02")]
        public void ReduceStock_ValidReduction_DoesNotRaise_AndLeavesRemainder(int kg, int expectedLeft)
        {
            var rice = Build(qty: 10);

            Assert.That(() => { rice.ReduceStock(kg); }, Throws.Nothing);
            Assert.That(rice.QuantityKg, Is.EqualTo((decimal)expectedLeft));
        }
    }
}