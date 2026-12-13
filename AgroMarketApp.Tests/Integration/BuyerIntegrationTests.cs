using AgroMarketApp.Exceptions;
using NUnit.Framework;


namespace AgroMarketApp.Tests.Integration
{
    [TestFixture]
    [Category("Integration")]
    public class BuyerIntegrationTests : IntegrationTestBase
    {
        [Test]
        [Property("TestCase", "TC07")]
        public void GetBuyerById_UnknownId_RaisesBuyerNotFoundException_WithCorrectMessage()
        {
            Assert.That(() => { NewBuyerService().GetBuyerById(int.MaxValue); },
                        Throws.TypeOf<BuyerNotFoundException>()
                              .With.Message.EqualTo($"Buyer with ID {int.MaxValue} was not found."));
        }

        [Test]
        [Property("TestCase", "TC07")]
        public void GetBuyerById_ExistingId_DoesNotRaise()
        {
            var buyer = CreateBuyer();

            Assert.That(() => { NewBuyerService().GetBuyerById(buyer.BuyerID); }, Throws.Nothing);
        }
    }
}
