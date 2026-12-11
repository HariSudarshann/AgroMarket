using AgroMarket_Console_App.Entity;
using System.Threading;

namespace AgroMarket_Console_App.Dao
{
    public class ConcurrencyScenarios
    {
        private readonly object stockLock = new object();

        // Scenario 1: parallel multi-farm order fulfillment with a worker pool and rollback.
        public async Task<List<string>> ParallelMultiFarmFulfillmentAsync(
            Dictionary<int, decimal> farmStock, Dictionary<int, decimal> requests, int workerCount = 3)
        {
            var log = new List<string> { Stamp("Before reservation") };
            var workerPool = new SemaphoreSlim(workerCount);
            var reserved = new List<(int FarmId, decimal Kg)>();
            bool anyFailed = false;

            var tasks = requests.Select(async request =>
            {
                await workerPool.WaitAsync();
                try
                {
                    await Task.Delay(300);   // simulates the call to each farm's stock system
                    lock (stockLock)
                    {
                        if (farmStock[request.Key] >= request.Value)
                        {
                            farmStock[request.Key] -= request.Value;
                            reserved.Add((request.Key, request.Value));
                        }
                        else
                        {
                            anyFailed = true;
                        }
                    }
                }
                finally
                {
                    workerPool.Release();
                }
            }).ToList();

            await Task.WhenAll(tasks);

            if (anyFailed)
            {
                lock (stockLock)
                {
                    foreach (var r in reserved) farmStock[r.FarmId] += r.Kg;   // rollback
                }
                log.Add("A farm failed its stock check, so every reservation was rolled back.");
            }
            else
            {
                log.Add($"All {requests.Count} farms reserved successfully.");
            }

            log.Add(Stamp("After reservation"));
            return log;
        }

        // Scenario 2: scan every farm's listings concurrently and flag near-expiry stock.
        public async Task<List<string>> BulkNearExpirySweepAsync(
            Dictionary<int, List<Produce>> listingsByFarm, int days = 3)
        {
            var log = new List<string> { Stamp("Before sweep") };

            var futures = listingsByFarm.Select(async kvp =>
            {
                await Task.Delay(200);   // simulates reading one farm's listings
                var flagged = kvp.Value.Where(p => p.IsNearExpiry(days)).Select(p => p.CropName).ToList();
                return (FarmId: kvp.Key, Flagged: flagged);
            }).ToList();

            var results = await Task.WhenAll(futures);

            foreach (var r in results)
            {
                string text = r.Flagged.Count == 0
                    ? "no near-expiry stock"
                    : string.Join(", ", r.Flagged) + " flagged for discounting";
                log.Add($"Farm {r.FarmId}: {text}");
            }

            log.Add(Stamp("After sweep"));
            return log;
        }

        // Scenario 3: recalculate ETA windows for all routes concurrently, on a repeating interval.
        public async Task<List<string>> DeliveryRouteEtaRecalculationAsync(
            List<DeliveryRoute> routes, int cycles = 3, int intervalMs = 500)
        {
            var log = new List<string> { Stamp("Before ETA recalculation") };

            for (int cycle = 1; cycle <= cycles; cycle++)
            {
                var tasks = routes.Select(async route =>
                {
                    await Task.Delay(150);   // simulates a traffic / ETA lookup
                    var window = route.EstimateDeliveryWindow();
                    return $"Route {route.RouteID} ({route.Farm.FarmName} -> {route.Buyer.BusinessName}): " +
                           $"{window.Earliest:HH:mm} - {window.Latest:HH:mm}";
                }).ToList();

                var lines = await Task.WhenAll(tasks);
                log.Add($"Cycle {cycle}:");
                log.AddRange(lines.Select(l => "  " + l));

                await Task.Delay(intervalMs);   // wait for the next scheduled run
            }

            log.Add(Stamp("After ETA recalculation"));
            return log;
        }

        // Scenario 4: load a farm's dashboard parts concurrently with futures.
        public async Task<List<string>> DashboardLoadAsync(int farmId, List<Produce> listings, List<Order> orders)
        {
            var log = new List<string> { Stamp("Before dashboard load") };

            Task<int> activeTask = Task.Run(async () =>
            {
                await Task.Delay(200);
                return listings.Count(p => p.FarmID == farmId && !p.IsExpired);
            });

            Task<List<string>> alertsTask = Task.Run(async () =>
            {
                await Task.Delay(300);
                return listings.Where(p => p.FarmID == farmId && p.IsNearExpiry(3))
                               .Select(p => p.CropName).ToList();
            });

            Task<int> incomingTask = Task.Run(async () =>
            {
                await Task.Delay(250);
                return orders.Count(o => o.Status == "Placed" && o.Items.Any(i => i.Produce.FarmID == farmId));
            });

            Task<decimal> revenueTask = Task.Run(async () =>
            {
                await Task.Delay(350);
                return orders.Where(o => o.Status == "Confirmed")
                             .SelectMany(o => o.Items)
                             .Where(i => i.Produce.FarmID == farmId)
                             .Sum(i => i.Subtotal().Amount);
            });

            await Task.WhenAll(activeTask, alertsTask, incomingTask, revenueTask);

            log.Add($"Active listings: {activeTask.Result}");
            log.Add($"Near-expiry alerts: {(alertsTask.Result.Count == 0 ? "none" : string.Join(", ", alertsTask.Result))}");
            log.Add($"Incoming orders: {incomingTask.Result}");
            log.Add($"Revenue (confirmed): INR {revenueTask.Result:N2}");
            log.Add(Stamp("After dashboard load"));
            return log;
        }

        private static string Stamp(string label) => $"{label}: {DateTime.Now:HH:mm:ss.fff}";
    }
}
