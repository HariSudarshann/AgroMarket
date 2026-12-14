using AgroMarketApp.Entity;

namespace AgroMarketApp.Tests
{
    // Builds the objects the tests need. Change a constructor here, not in every test.
    public static class TestData
    {
        public static Buyer MakeBuyer(int id = 1) =>
            new Buyer(id, "Fresh Mart", "orders@freshmart.in", "Chennai");

        // Non-perishable rice, best-before 200 days away: never discounted.
        public static NonPerishable MakeRice(int id = 1, int farmId = 1, decimal qty = 100m, decimal price = 50m) =>
            new NonPerishable(id, farmId, "Rice", qty, price, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(200));

        // Perishable tomato. Best-before is 'bestBeforeInDays' from today.
        public static Perishable MakeTomato(int id = 2, int farmId = 1, decimal qty = 100m, decimal price = 40m,
                                            int bestBeforeInDays = 2) =>
            new Perishable(id, farmId, "Tomato", qty, price, DateTime.Today.AddDays(-2),
                           DateTime.Today.AddDays(bestBeforeInDays), 4);

        // Listing for the report tests. Best-before is 'bestBeforeDays' from today.
        public static NonPerishable MakeListing(string crop, int farmId = 1, decimal qty = 10m,
                                                decimal price = 10m, int bestBeforeDays = 200) =>
            new NonPerishable(0, farmId, crop, qty, price, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(bestBeforeDays));

        public static OrderItem MakeItem(Produce produce, decimal kg) =>
            new OrderItem { Produce = produce, QuantityKg = kg };

        // Order for buyer 1. AddItem runs the item rules, so every item must be valid.
        public static Order MakeOrder(params OrderItem[] items)
        {
            var order = new Order { OrderID = 1, Buyer = MakeBuyer(), OrderDate = DateTime.Today, Status = "Placed" };
            foreach (var item in items) order.AddItem(item);
            return order;
        }
    }
}