using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Exceptions;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarket_Console_App.Services
{
    public class BuyerService : IBuyerService
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;
        private readonly IOrderService orderService;   // depends on the interface, not the class

        public BuyerService(IOrderService orderService)
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        }

        // Throws BuyerNotFoundException so the menu can report "not found".
        public Buyer GetBuyerById(int buyerId)
        {
            Buyer buyer = db.Query(
                "SELECT BuyerID, BusinessName, ContactEmail, City FROM Buyer WHERE BuyerID = @BuyerID",
                MapBuyer, new SqlParameter("@BuyerID", buyerId)).FirstOrDefault();

            return buyer ?? throw new BuyerNotFoundException($"Buyer with ID {buyerId} was not found.");
        }

        public List<Buyer> GetAllBuyers() =>
            db.Query("SELECT BuyerID, BusinessName, ContactEmail, City FROM Buyer ORDER BY BuyerID", MapBuyer);

        public int AddBuyer(Buyer buyerData)
        {
            ValidateBuyer(buyerData);
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Buyer (BusinessName, ContactEmail, City) VALUES (@BusinessName, @ContactEmail, @City); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@BusinessName", buyerData.BusinessName),
                new SqlParameter("@ContactEmail", buyerData.ContactEmail),
                new SqlParameter("@City", buyerData.City)));
            buyerData.BuyerID = newId;
            return newId;
        }

        public bool UpdateBuyer(Buyer buyerData)
        {
            ValidateBuyer(buyerData);
            return db.Execute(
                "UPDATE Buyer SET BusinessName = @BusinessName, ContactEmail = @ContactEmail, City = @City WHERE BuyerID = @BuyerID",
                new SqlParameter("@BusinessName", buyerData.BusinessName),
                new SqlParameter("@ContactEmail", buyerData.ContactEmail),
                new SqlParameter("@City", buyerData.City),
                new SqlParameter("@BuyerID", buyerData.BuyerID)) > 0;
        }

        public bool DeleteBuyer(int buyerId) =>
            db.Execute("DELETE FROM Buyer WHERE BuyerID = @BuyerID", new SqlParameter("@BuyerID", buyerId)) > 0;

        // Domain operation: checks the buyer exists, applies the entity rules, then saves the order.
        public int PlaceOrder(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            if (order.Buyer == null) throw new ArgumentException("Order must reference a buyer.");

            Buyer buyer = GetBuyerById(order.Buyer.BuyerID);   // throws BuyerNotFoundException
            buyer.PlaceOrder(order);                           // entity rules: at least one item
            return orderService.AddOrder(order);               // saved in one transaction
        }

        private static Buyer MapBuyer(SqlDataReader r) =>
            new Buyer(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));

        private static void ValidateBuyer(Buyer buyerData)
        {
            if (buyerData == null) throw new ArgumentNullException(nameof(buyerData));
            if (string.IsNullOrWhiteSpace(buyerData.ContactEmail) || buyerData.ContactEmail.Count(c => c == '@') != 1)
                throw new ArgumentException("ContactEmail must contain a single '@'.");
        }
    }
}
