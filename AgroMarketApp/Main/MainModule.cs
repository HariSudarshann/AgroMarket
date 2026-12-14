using AgroMarketApp.Entity;
using System.Globalization;
using AgroMarketApp.Exceptions;
using AgroMarketApp.Services;
using AgroMarketApp.Util;

namespace AgroMarketApp.Main
{
    public static class MainModule
    {
        private static IFarmService farmService;
        private static IBuyerService buyerService;
        private static IProduceService produceService;
        private static IOrderService orderService;
        private static IOrderItemService orderItemService;
        private static IDeliveryRouteService routeService;

        private static readonly ReportGenerator reports = new ReportGenerator();
        private static readonly ConcurrencyScenarios concurrency = new ConcurrencyScenarios();

        // Runs the menu loop until the user chooses Exit.
        public static async Task RunAsync()
        {
            try
            {
                InitializeServices();
                bool running = true;

                while (running)
                {
                    ShowMainMenu();
                    string choice = ReadText("Choose an option: ");

                    try
                    {
                        switch (choice)
                        {
                            case "1": FarmMenu(); break;
                            case "2": BuyerMenu(); break;
                            case "3": ProduceMenu(); break;
                            case "4": OrderMenu(); break;
                            case "5": OrderItemMenu(); break;
                            case "6": DeliveryRouteMenu(); break;
                            case "7": DomainDemo(); break;
                            case "8": ReportsMenu(); break;
                            case "9": await RunConcurrencyDemoAsync(); break;
                            case "0": running = false; break;
                            default: Console.WriteLine("Invalid option. Please try again."); break;
                        }
                    }
                    catch (Exception ex)
                    {
                        HandleException(ex);   // the console never crashes
                    }
                }

                Console.WriteLine("Thank You!!!!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"AgroMarket could not start: {ex.Message}");
            }
            finally
            {
                DBConnection.CloseConnection();
            }
        }

        private static void InitializeServices()
        {
            farmService = new FarmService();
            buyerService = new BuyerService();
            produceService = new ProduceService();
            orderService = new OrderService();
            orderItemService = new OrderItemService();
            routeService = new DeliveryRouteService();
        }

        // ---------- Main menu ----------

        private static void ShowMainMenu()
        {
            Console.WriteLine("\n==================== AgroMarket ====================");
            Console.WriteLine("1. Farm operations");
            Console.WriteLine("2. Buyer operations");
            Console.WriteLine("3. Produce operations");
            Console.WriteLine("4. Order operations");
            Console.WriteLine("5. Order item operations");
            Console.WriteLine("6. Delivery route operations");
            Console.WriteLine("7. Domain operations (in-memory demo)");
            Console.WriteLine("8. Reports");
            Console.WriteLine("9. Concurrency demo");
            Console.WriteLine("0. Exit");
        }

        // ---------- Farm ----------

        private static void FarmMenu()
        {
            switch (ShowSubMenu("Farm operations", "Get farm by ID", "Get all farms",
                                "Add farm", "Update farm", "Delete farm"))
            {
                case "1":
                    ShowAll(farmService.GetAllFarms());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Show(farmService.GetFarmById(ReadInt("Farm ID: ")), "Farm not found.");
                    break;

                case "2":
                    ShowAll(farmService.GetAllFarms());
                    break;

                case "3":
                    {
                        var farm = new Farm
                        {
                            FarmName = ReadText("Farm name: "),
                            Region = ReadText("Region: "),
                            OwnerName = ReadText("Owner name: ")
                        };
                        Console.WriteLine($"Farm added with ID {farmService.AddFarm(farm)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(farmService.GetAllFarms());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var farm = farmService.GetFarmById(ReadInt("Farm ID to update: "))
                            ?? throw new ArgumentException("Farm not found.");
                        farm.FarmName = KeepIfBlank(farm.FarmName, ReadText($"Farm name ({farm.FarmName}): "));
                        farm.Region = KeepIfBlank(farm.Region, ReadText($"Region ({farm.Region}): "));
                        farm.OwnerName = KeepIfBlank(farm.OwnerName, ReadText($"Owner ({farm.OwnerName}): "));
                        Console.WriteLine(farmService.UpdateFarm(farm) ? "Farm updated." : "Update failed.");
                        break;
                    }

                case "5":
                    ShowAll(farmService.GetAllFarms());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(farmService.DeleteFarm(ReadInt("Farm ID to delete: "))
                        ? "Farm deleted." : "Farm not found.");
                    break;
            }
        }

        // ---------- Buyer ----------

        private static void BuyerMenu()
        {
            switch (ShowSubMenu("Buyer operations", "Get buyer by ID", "Get all buyers", "Add buyer",
                                "Update buyer", "Delete buyer", "Place an order for a buyer"))
            {
                case "1":
                    ShowAll(buyerService.GetAllBuyers());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Show(buyerService.GetBuyerById(ReadInt("Buyer ID: ")));   // throws BuyerNotFoundException if missing
                    break;

                case "2":
                    ShowAll(buyerService.GetAllBuyers());
                    break;

                case "3":
                    {
                        var buyer = new Buyer
                        {
                            BusinessName = ReadText("Business name: "),
                            ContactEmail = ReadText("Contact email: "),
                            City = ReadText("City: ")
                        };
                        Console.WriteLine($"Buyer added with ID {buyerService.AddBuyer(buyer)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(buyerService.GetAllBuyers());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var buyer = buyerService.GetBuyerById(ReadInt("Buyer ID to update: "));
                        buyer.BusinessName = KeepIfBlank(buyer.BusinessName, ReadText($"Business name ({buyer.BusinessName}): "));
                        buyer.ContactEmail = KeepIfBlank(buyer.ContactEmail, ReadText($"Email ({buyer.ContactEmail}): "));
                        buyer.City = KeepIfBlank(buyer.City, ReadText($"City ({buyer.City}): "));
                        Console.WriteLine(buyerService.UpdateBuyer(buyer) ? "Buyer updated." : "Update failed.");
                        break;
                    }

                case "5":
                    ShowAll(buyerService.GetAllBuyers());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(buyerService.DeleteBuyer(ReadInt("Buyer ID to delete: "))
                        ? "Buyer deleted." : "Buyer not found.");
                    break;

                case "6":
                    {
                        ShowAll(buyerService.GetAllBuyers());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var order = new Order { Buyer = buyerService.GetBuyerById(ReadInt("Buyer ID: ")), OrderDate = DateTime.Today };
                        AddItemsInteractively(order);
                        Console.WriteLine($"Order placed with ID {buyerService.PlaceOrder(order)}.");
                        break;
                    }
            }
        }

        // ---------- Produce ----------

        private static void ProduceMenu()
        {
            switch (ShowSubMenu("Produce operations", "Get produce by ID", "Get all produce",
                                "Add produce", "Update produce", "Delete produce"))
            {
                case "1":
                    ShowAll(produceService.GetAllProduces());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Show(produceService.GetProduceById(ReadInt("Produce ID: ")), "Produce not found.");
                    break;

                case "2":
                    ShowAll(produceService.GetAllProduces());
                    break;

                case "3":
                    {
                        var item = ProduceFactory.Create(0, ReadInt("Farm ID: "), ReadText("Crop name: "),
                                                         ReadDecimal("Quantity (kg): "), ReadDecimal("Price per kg: "),
                                                         ReadDate("Harvest date (yyyy-MM-dd): "),
                                                         ReadDate("Best-before date (yyyy-MM-dd): "));
                        Console.WriteLine($"Produce added with ID {produceService.AddProduce(item)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(produceService.GetAllProduces());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        int id = ReadInt("Produce ID to update: ");
                        var item = ProduceFactory.Create(id, ReadInt("Farm ID: "), ReadText("Crop name: "),
                                                         ReadDecimal("Quantity (kg): "), ReadDecimal("Price per kg: "),
                                                         ReadDate("Harvest date (yyyy-MM-dd): "),
                                                         ReadDate("Best-before date (yyyy-MM-dd): "));
                        Console.WriteLine(produceService.UpdateProduce(item) ? "Produce updated." : "Produce not found.");
                        break;
                    }

                case "5":
                    ShowAll(produceService.GetAllProduces());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(produceService.DeleteProduce(ReadInt("Produce ID to delete: "))
                        ? "Produce deleted." : "Produce not found.");
                    break;
            }
        }

        // ---------- Orders ----------

        private static void OrderMenu()
        {
            switch (ShowSubMenu("Order operations", "Get order by ID", "Get all orders", "Create order",
                                "Update order status", "Delete order", "Confirm order (reserve stock)",
                                "Calculate and save total"))
            {
                case "1":
                    ShowAll(orderService.GetAllOrders());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    var orderobj = orderService.GetOrderById(ReadInt("Order ID: "));
                    if (orderobj == null)
                    {
                        Console.WriteLine("Order not found.");
                        break;
                    }
                    Console.WriteLine(orderobj);
                    foreach (var item in orderobj.Items) Console.WriteLine($"   {item}");
                    break;

                case "2":
                    ShowAll(orderService.GetAllOrders());
                    break;

                case "3":
                    {
                        var order = new Order { Buyer = buyerService.GetBuyerById(ReadInt("Buyer ID: ")), OrderDate = ReadDate("Order date (yyyy-MM-dd): ") };
                        AddItemsInteractively(order);
                        Console.WriteLine($"Order created with ID {orderService.AddOrder(order)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(orderService.GetAllOrders());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var order = orderService.GetOrderById(ReadInt("Order ID to update: "))
                            ?? throw new ArgumentException("Order not found.");
                        order.Status = KeepIfBlank(order.Status, ReadText($"New status ({order.Status}): "));
                        Console.WriteLine(orderService.UpdateOrder(order) ? "Order updated." : "Update failed.");
                        break;
                    }

                case "5":
                    ShowAll(orderService.GetAllOrders());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(orderService.DeleteOrder(ReadInt("Order ID to delete: "))
                        ? "Order deleted." : "Order not found.");
                    break;

                case "6":
                    ShowAll(orderService.GetAllOrders());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    var order1 = orderService.GetOrderById(ReadInt("Order ID to confirm: "))
                                            ?? throw new ArgumentException("Order not found.");
                    orderService.ConfirmOrder(order1);      // checks rules and reserves stock
                    orderService.UpdateOrder(order1);       // saves the confirmed status
                    Console.WriteLine("Order confirmed and stock reserved.");
                    break;

                case "7":
                    ShowAll(orderService.GetAllOrders());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine($"Total: {orderService.CalculateTotal(ReadInt("Order ID: "))}");
                    break;
            }
        }

        // ---------- Order items ----------

        private static void OrderItemMenu()
        {
            switch (ShowSubMenu("Order item operations", "Get order item by ID", "Get all order items",
                                "Add order item", "Update order item quantity", "Delete order item", "Get subtotal"))
            {
                case "1":
                    ShowAll(orderItemService.GetAllOrderItems());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Show(orderItemService.GetOrderItemById(ReadInt("Order item ID: ")), "Order item not found.");
                    break;

                case "2":
                    ShowAll(orderItemService.GetAllOrderItems());
                    break;

                case "3":
                    {
                        var item = new OrderItem
                        {
                            OrderID = ReadInt("Order ID: "),
                            Produce = produceService.GetProduceById(ReadInt("Produce ID: ")),
                            QuantityKg = ReadDecimal("Quantity (kg): ")
                        };
                        Console.WriteLine($"Order item added with ID {orderItemService.AddOrderItem(item)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(orderItemService.GetAllOrderItems());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var item = orderItemService.GetOrderItemById(ReadInt("Order item ID: "))
                            ?? throw new ArgumentException("Order item not found.");
                        item.QuantityKg = ReadDecimal($"New quantity ({item.QuantityKg} kg): ");
                        Console.WriteLine(orderItemService.UpdateOrderItem(item) ? "Order item updated." : "Update failed.");
                        break;
                    }

                case "5":
                    ShowAll(orderItemService.GetAllOrderItems());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(orderItemService.DeleteOrderItem(ReadInt("Order item ID to delete: "))
                        ? "Order item deleted." : "Order item not found.");
                    break;

                case "6":
                    ShowAll(orderItemService.GetAllOrderItems());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine($"Subtotal: {orderItemService.GetSubtotal(ReadInt("Order item ID: "))}");
                    break;
            }
        }

        // ---------- Delivery routes ----------

        private static void DeliveryRouteMenu()
        {
            switch (ShowSubMenu("Delivery route operations", "Get route by ID", "Get all routes", "Add route",
                                "Update route", "Delete route", "Estimate delivery window"))
            {
                case "1":
                    ShowAll(routeService.GetAllDeliveryRoutes());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Show(routeService.GetDeliveryRouteById(ReadInt("Route ID: ")), "Route not found.");
                    break;

                case "2":
                    ShowAll(routeService.GetAllDeliveryRoutes());
                    break;

                case "3":
                    {
                        var route = new DeliveryRoute
                        {
                            Farm = farmService.GetFarmById(ReadInt("Farm ID: ")) ?? throw new ArgumentException("Farm not found."),
                            Buyer = buyerService.GetBuyerById(ReadInt("Buyer ID: ")),
                            DistanceKm = ReadDecimal("Distance (km): "),
                            EstimatedHours = ReadDecimal("Estimated hours: ")
                        };
                        Console.WriteLine($"Route added with ID {routeService.AddDeliveryRoute(route)}.");
                        break;
                    }

                case "4":
                    {
                        ShowAll(routeService.GetAllDeliveryRoutes());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var route = routeService.GetDeliveryRouteById(ReadInt("Route ID to update: "))
                            ?? throw new ArgumentException("Route not found.");
                        route.DistanceKm = ReadDecimal($"Distance ({route.DistanceKm} km): ");
                        route.EstimatedHours = ReadDecimal($"Estimated hours ({route.EstimatedHours}): ");
                        Console.WriteLine(routeService.UpdateDeliveryRoute(route) ? "Route updated." : "Update failed.");
                        break;
                    }

                case "5":
                    ShowAll(routeService.GetAllDeliveryRoutes());
                    Console.WriteLine("---------------------------------------------------------------");
                    Console.WriteLine();
                    Console.WriteLine(routeService.DeleteDeliveryRoute(ReadInt("Route ID to delete: "))
                        ? "Route deleted." : "Route not found.");
                    break;

                case "6":
                    {
                        ShowAll(routeService.GetAllDeliveryRoutes());
                        Console.WriteLine("---------------------------------------------------------------");
                        Console.WriteLine();
                        var (earliest, latest) = routeService.EstimateDeliveryWindow(ReadInt("Route ID: "));
                        Console.WriteLine($"Estimated arrival between {earliest:yyyy-MM-dd HH:mm} and {latest:yyyy-MM-dd HH:mm}.");
                        break;
                    }
            }
        }

        // ---------- Domain operations (in memory, no database) ----------

        private static void DomainDemo()
        {
            Console.WriteLine("\n== Domain model demo (no database) ==");

            var farm = new Farm(1, "Green Valley", "Coimbatore", "Ravi");
            var tomato = new Perishable(1, 1, "Tomato", 100m, 40m, DateTime.Today.AddDays(-2), DateTime.Today.AddDays(2), 4);
            var rice = new NonPerishable(2, 1, "Rice", 500m, 60m, DateTime.Today.AddDays(-30), DateTime.Today.AddDays(300));
            farm.ListProduce(tomato);
            farm.ListProduce(rice);

            // Polymorphism: one loop over the base type, no type checks.
            Console.WriteLine("Listed produce (polymorphic loop):");
            foreach (Produce p in farm.ListedProduce)
            {
                Console.WriteLine($"  {p.CropName}: {p.GetStorageType()} | sale price {p.CalculateSalePrice():N2}/kg | near expiry: {p.IsNearExpiry(3)}");
            }

            var buyer = new Buyer(1, "Fresh Mart", "orders@freshmart.in", "Chennai");
            var order = new Order { OrderID = 1, Buyer = buyer, OrderDate = DateTime.Today };
            order.AddItem(new OrderItem { Produce = tomato, QuantityKg = 20 });
            order.AddItem(new OrderItem { Produce = rice, QuantityKg = 50 });
            Console.WriteLine($"Order total: {order.CalculateTotal()}");
            order.Confirm();
            Console.WriteLine($"Order status after Confirm(): {order.Status}");

            Console.WriteLine("\nRule checks:");
            TryDemo("Negative quantity", () => new NonPerishable(3, 1, "Corn", -5, 10, DateTime.Today, DateTime.Today.AddDays(10)));
            TryDemo("Email without a single '@'", () => new Buyer(2, "Bad Mail Co", "invalid-email", "Pune"));
            TryDemo("Best-before before harvest", () => new NonPerishable(4, 1, "Beans", 10, 10, DateTime.Today, DateTime.Today.AddDays(-1)));
            TryDemo("Reduce more than listed", () => tomato.ReduceStock(1000));
            TryDemo("Confirm an empty order", () => new Order().Confirm());
            TryDemo("Add expired produce", () => order.AddItem(new OrderItem
            {
                Produce = new NonPerishable(5, 1, "Spinach", 10, 20, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1)),
                QuantityKg = 1
            }));

            var route = new DeliveryRoute(1, farm, buyer, 45.5m, 2.0m);
            var (earliest, latest) = route.EstimateDeliveryWindow();
            Console.WriteLine($"\nDelivery window from now: {earliest:HH:mm} to {latest:HH:mm}");
        }

        private static void TryDemo(string label, Action action)
        {
            try
            {
                action();
                Console.WriteLine($"  {label}: accepted (no rule broken)");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"  {label}: rejected -> {ex.GetType().Name}: {ex.Message}");
            }
        }

        // ---------- Reports ----------

        private static void ReportsMenu()
        {
            switch (ShowSubMenu("Reports", "Perishables near expiry", "Top selling crops",
                                "Most profitable farms", "Low stock listings",
                                "Monthly order volume by region", "Frequent buyers"))
            {
                case "1":
                    {
                        int days = ReadInt("Days from today: ");
                        ShowAll(reports.GetPerishablesNearExpiry(produceService.GetAllProduces(), days));
                        break;
                    }

                case "2":
                    {
                        int topN = ReadInt("Top N: ");
                        foreach (var r in reports.GetTopSellingCrops(orderItemService.GetAllOrderItems(), topN))
                            Console.WriteLine($"  {r.CropName}: {r.TotalKg} kg");
                        break;
                    }

                case "3":
                    {
                        int topN = ReadInt("Top N: ");
                        foreach (var r in reports.GetMostProfitableFarms(orderService.GetAllOrders(), topN))
                            Console.WriteLine($"  Farm {r.FarmID}: INR {r.Revenue:N2}");
                        break;
                    }

                case "4":
                    {
                        decimal threshold = ReadDecimal("Stock threshold (kg): ");
                        ShowAll(reports.GetLowStockListings(produceService.GetAllProduces(), threshold));
                        break;
                    }

                case "5":
                    {
                        var regionLookup = farmService.GetAllFarms().ToDictionary(f => f.FarmID, f => f.Region);
                        foreach (var r in reports.GetMonthlyOrderVolumeByRegion(orderService.GetAllOrders(), regionLookup))
                            Console.WriteLine($"  {r.Region} {r.Year}-{r.Month:D2}: {r.OrderCount} order(s)");
                        break;
                    }

                case "6":
                    {
                        int min = ReadInt("Show buyers with more orders than: ");
                        foreach (var r in reports.GetFrequentBuyers(orderService.GetAllOrders(), min))
                            Console.WriteLine($"  {r.Buyer.BusinessName}: {r.OrderCount} orders");
                        break;
                    }
            }
        }

        // ---------- Concurrency demo ----------

        private static async Task RunConcurrencyDemoAsync()
        {
            var listings = produceService.GetAllProduces();
            if (listings.Count == 0)
            {
                Console.WriteLine("No produce in the database yet. Add some first.");
                return;
            }

            Console.WriteLine("\n-- 1. Parallel multi-farm order fulfilment --");
            var stock = listings.GroupBy(p => p.FarmID).ToDictionary(g => g.Key, g => g.Sum(p => p.QuantityKg));
            var requests = stock.Keys.Take(2).ToDictionary(k => k, k => 5m);
            PrintLog(await concurrency.ParallelMultiFarmFulfillmentAsync(stock, requests));

            Console.WriteLine("\n-- 2. Bulk near-expiry sweep --");
            var byFarm = listings.GroupBy(p => p.FarmID).ToDictionary(g => g.Key, g => g.ToList());
            PrintLog(await concurrency.BulkNearExpirySweepAsync(byFarm));

            Console.WriteLine("\n-- 3. Delivery route ETA recalculation --");
            PrintLog(await concurrency.DeliveryRouteEtaRecalculationAsync(routeService.GetAllDeliveryRoutes()));

            Console.WriteLine("\n-- 4. Farm dashboard load --");
            int farmId = listings[0].FarmID;
            PrintLog(await concurrency.DashboardLoadAsync(farmId, listings, orderService.GetAllOrders()));
        }

        // ---------- Helpers ----------

        private static void AddItemsInteractively(Order order)
        {
            while (true)
            {
                int produceId = ReadInt("Produce ID to add (0 = finish): ");
                if (produceId == 0) break;

                var prod = produceService.GetProduceById(produceId)
                    ?? throw new ArgumentException($"Produce {produceId} was not found.");
                order.AddItem(new OrderItem { Produce = prod, QuantityKg = ReadDecimal("Quantity (kg): ") });
            }
        }

        private static string ShowSubMenu(string title, params string[] options)
        {
            Console.WriteLine($"\n-- {title} --");
            for (int i = 0; i < options.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {options[i]}");
            }
            Console.WriteLine("0. Back");
            return ReadText("Choose: ");
        }

        private static void HandleException(Exception ex)
        {
            switch (ex)
            {
                case BuyerNotFoundException:
                    Console.WriteLine($"Not found: {ex.Message}");
                    break;

                case InsufficientProduceException:
                case ProduceExpiredException:
                case InvalidListingException:
                case EmptyOrderException:
                case DeliveryRouteNotFoundException:
                case StockReservationConflictException:
                    Console.WriteLine($"Business rule: {ex.Message}");
                    break;

                default:
                    Console.WriteLine($"Error: {ex.Message}");
                    if (ex.InnerException != null)
                        Console.WriteLine($"Details: {ex.InnerException.Message}");
                    break;
            }
        }

        private static void Show(object item, string notFoundMessage = "Not found.")
        {
            Console.WriteLine(item ?? notFoundMessage);
        }

        private static void ShowAll<T>(IEnumerable<T> items)
        {
            bool any = false;
            foreach (var item in items)
            {
                any = true;
                Console.WriteLine(item);
            }
            if (!any) Console.WriteLine("(no records)");
        }

        private static void PrintLog(List<string> lines)
        {
            foreach (var line in lines) Console.WriteLine(line);
        }

        private static string KeepIfBlank(string current, string input) =>
            string.IsNullOrWhiteSpace(input) ? current : input;

        private static string ReadText(string prompt)
        {
            Console.Write(prompt);
            return (Console.ReadLine() ?? "").Trim();
        }

        private static int ReadInt(string prompt)
        {
            while (true)
            {
                if (int.TryParse(ReadText(prompt), out int value)) return value;
                Console.WriteLine("Please enter a whole number.");
            }
        }

        private static decimal ReadDecimal(string prompt)
        {
            while (true)
            {
                if (decimal.TryParse(ReadText(prompt), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal value))
                    return value;
                Console.WriteLine("Please enter a number.");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                if (DateTime.TryParseExact(ReadText(prompt), "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                           DateTimeStyles.None, out DateTime value))
                    return value;
                Console.WriteLine("Please use the format yyyy-MM-dd.");
            }
        }
    }
}
