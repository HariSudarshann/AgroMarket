using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class BuyerDao : IBuyerDao
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public BuyerDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Buyer GetBuyerById(int buyerId) =>
            db.Query("SELECT BuyerID, BusinessName, ContactEmail, City FROM Buyer WHERE BuyerID = @BuyerID",
                     MapBuyer, new SqlParameter("@BuyerID", buyerId)).FirstOrDefault();

        public List<Buyer> GetAllBuyers() =>
            db.Query("SELECT BuyerID, BusinessName, ContactEmail, City FROM Buyer ORDER BY BuyerID", MapBuyer);

        public int AddBuyer(Buyer buyerData)
        {
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Buyer (BusinessName, ContactEmail, City) VALUES (@BusinessName, @ContactEmail, @City); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@BusinessName", buyerData.BusinessName),
                new SqlParameter("@ContactEmail", buyerData.ContactEmail),
                new SqlParameter("@City", buyerData.City)));
            buyerData.BuyerID = newId;
            return newId;
        }

        public bool UpdateBuyer(Buyer buyerData) =>
            db.Execute("UPDATE Buyer SET BusinessName = @BusinessName, ContactEmail = @ContactEmail, City = @City " +
                       "WHERE BuyerID = @BuyerID",
                       new SqlParameter("@BusinessName", buyerData.BusinessName),
                       new SqlParameter("@ContactEmail", buyerData.ContactEmail),
                       new SqlParameter("@City", buyerData.City),
                       new SqlParameter("@BuyerID", buyerData.BuyerID)) > 0;

        public bool DeleteBuyer(int buyerId) =>
            db.Execute("DELETE FROM Buyer WHERE BuyerID = @BuyerID",
                       new SqlParameter("@BuyerID", buyerId)) > 0;

        private static Buyer MapBuyer(SqlDataReader r) =>
            new Buyer(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));
    }
}