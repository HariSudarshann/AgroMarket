using AgroMarketApp.Entity;
using AgroMarketApp.Services;
using NUnit.Framework;


namespace AgroMarketApp.Tests.Services
{
    [TestFixture]
    [Category("Unit")]
    public class ProduceFactoryTests
    {
        // Boundary: 30 days shelf life is perishable, 31 days is not.
        [TestCase(1, true)]
        [TestCase(30, true)]
        [TestCase(31, false)]
        public void Create_ShelfLifeBoundary_ChoosesCorrectSubtype(int shelfLifeDays, bool expectPerishable)
        {
            var harvest = DateTime.Today;

            var produce = ProduceFactory.Create(1, 1, "Crop", 10m, 10m, harvest, harvest.AddDays(shelfLifeDays));

            Assert.That(produce is Perishable, Is.EqualTo(expectPerishable));
        }
    }
}
