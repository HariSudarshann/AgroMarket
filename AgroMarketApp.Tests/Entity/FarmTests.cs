using AgroMarketApp.Entity;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Tests.Helpers;
using NUnit.Framework;

namespace AgroMarketApp.Tests.Entity
{
    [TestFixture]
    [Category("Unit")]
    public class FarmTests
    {
        [Test]
        public void ListProduce_Null_RaisesInvalidListingException()
        {
            var farm = new Farm(7, "Green", "Coimbatore", "Ravi");

            Assert.That(() => farm.ListProduce(null), Throws.TypeOf<InvalidListingException>()
                .With.Message.EqualTo("Produce cannot be null."));
        }

        [Test]
        public void ListProduce_ValidProduce_DoesNotRaise_AndSetsFarmId()
        {
            var farm = new Farm(7, "Green", "Coimbatore", "Ravi");
            var rice = TestData.MakeRice(farmId: 0);

            Assert.That(() => farm.ListProduce(rice), Throws.Nothing);
            Assert.That(rice.FarmID, Is.EqualTo(7));
            Assert.That(farm.ListedProduce, Has.Count.EqualTo(1));
        }

        [Test]
        public void FarmName_Blank_RaisesArgumentException()
        {
            Assert.That(() => { new Farm(1, " ", "Region", "Owner"); }, Throws.TypeOf<ArgumentException>()
                .With.Message.EqualTo("FarmName is required."));
        }
    }
}
