using AgroMarket_Console_App.Entity;
using static System.Runtime.InteropServices.JavaScript.JSType;


namespace AgroMarket_Console_App.Dao
{
    public class ReportGenerator
    {
        // Produce whose best - before date falls within 'daysThreshold' days from today.
        public List<Produce> GetPerishablesNearExpiry(List<Produce> produce, int daysThreshold)
        {
            if (produce == null || produce.Count == 0 || daysThreshold < 0) return new List<Produce>();
            return produce.Where(p => p.IsNearExpiry(daysThreshold)).ToList();
        }

        // Group order items by crop, sum kg, return the topN best sellers.
        public List<(string CropName, decimal TotalKg)> GetTopSellingCrops(List<OrderItem> items, int topN)
        {
            if (items == null || items.Count == 0 || topN <= 0) return new();
            return items
                .GroupBy(i => i.Produce.CropName)
                .Select(g => (CropName: g.Key, TotalKg: g.Sum(i => i.QuantityKg)))
                .OrderByDescending(x => x.TotalKg)
                .Take(topN)
                .ToList();
        }

        // Group order revenue by originating farm, return the topN most profitable.
        public List<(int FarmID, decimal Revenue)> GetMostProfitableFarms(List<Order> orders, int topN)
        {
            if (orders == null || orders.Count == 0 || topN <= 0) return new();
            return orders
                .SelectMany(o => o.Items)
                .GroupBy(i => i.Produce.FarmID)
                .Select(g => (FarmID: g.Key, Revenue: g.Sum(i => i.Subtotal().Amount)))
                .OrderByDescending(x => x.Revenue)
                .Take(topN)
                .ToList();
        }

        // Listings strictly below the stock threshold.
        public List<Produce> GetLowStockListings(List<Produce> produce, decimal thresholdKg)
        {
            if (produce == null || produce.Count == 0) return new List<Produce>();
            return produce.Where(p => p.QuantityKg < thresholdKg).ToList();
        }

        // Count each order once per (region, year, month). farmRegionLookup maps FarmID to Region.
        public List<(string Region, int Year, int Month, int OrderCount)> GetMonthlyOrderVolumeByRegion(
            List<Order> orders, Dictionary<int, string> farmRegionLookup)
        {
            if (orders == null || orders.Count == 0 || farmRegionLookup == null) return new();

            return orders
                .SelectMany(o => o.Items
                    .Where(i => farmRegionLookup.ContainsKey(i.Produce.FarmID))
                    .Select(i => (Region: farmRegionLookup[i.Produce.FarmID],
                                  Year: o.OrderDate.Year,
                                  Month: o.OrderDate.Month,
                                  OrderID: o.OrderID))
                    .Distinct())
                .GroupBy(x => (x.Region, x.Year, x.Month))
                .Select(g => (g.Key.Region, g.Key.Year, g.Key.Month, OrderCount: g.Count()))
                .OrderBy(x => x.Region).ThenBy(x => x.Year).ThenBy(x => x.Month)
                .ToList();
        }

        // Group orders by buyer and keep those with more than 'minOrders' orders.
        public List<(Buyer Buyer, int OrderCount)> GetFrequentBuyers(List<Order> orders, int minOrders)
        {
            if (orders == null || orders.Count == 0) return new();
            return orders
                .Where(o => o.Buyer != null)
                .GroupBy(o => o.Buyer.BuyerID)
                .Select(g => (Buyer: g.First().Buyer, OrderCount: g.Count()))
                .Where(x => x.OrderCount > minOrders)
                .OrderByDescending(x => x.OrderCount)
                .ToList();
        }
    }
}
