using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Exceptions;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;


namespace AgroMarket_Console_App.Services
{
    public class FarmService : IFarmService
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public FarmService()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Farm GetFarmById(int farmId) =>
            db.Query("SELECT FarmID, FarmName, Region, OwnerName FROM Farm WHERE FarmID = @FarmID",
                     MapFarm, new SqlParameter("@FarmID", farmId)).FirstOrDefault();

        public List<Farm> GetAllFarms() =>
            db.Query("SELECT FarmID, FarmName, Region, OwnerName FROM Farm ORDER BY FarmID", MapFarm);

        public int AddFarm(Farm farmData)
        {
            ValidateFarm(farmData);
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Farm (FarmName, Region, OwnerName) VALUES (@FarmName, @Region, @OwnerName); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@FarmName", farmData.FarmName),
                new SqlParameter("@Region", farmData.Region),
                new SqlParameter("@OwnerName", farmData.OwnerName)));
            farmData.FarmID = newId;
            return newId;
        }

        public bool UpdateFarm(Farm farmData)
        {
            ValidateFarm(farmData);
            return db.Execute(
                "UPDATE Farm SET FarmName = @FarmName, Region = @Region, OwnerName = @OwnerName WHERE FarmID = @FarmID",
                new SqlParameter("@FarmName", farmData.FarmName),
                new SqlParameter("@Region", farmData.Region),
                new SqlParameter("@OwnerName", farmData.OwnerName),
                new SqlParameter("@FarmID", farmData.FarmID)) > 0;
        }

        public bool DeleteFarm(int farmId) =>
            db.Execute("DELETE FROM Farm WHERE FarmID = @FarmID", new SqlParameter("@FarmID", farmId)) > 0;

        // Domain operation: list produce for this farm (checks the farm exists first).
        public int ListProduce(Produce produce)
        {
            if (produce == null) throw new InvalidListingException("Produce cannot be null.");
            if (GetFarmById(produce.FarmID) == null)
                throw new ArgumentException($"Farm {produce.FarmID} does not exist.");

            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Produce (FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate) " +
                "VALUES (@FarmID, @CropName, @QuantityKg, @PricePerKg, @HarvestDate, @BestBeforeDate); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                ProduceFactory.ToParameters(produce)));
            produce.ProduceID = newId;
            return newId;
        }

        // Domain operation: remove a produce listing belonging to this farm.
        public bool DelistProduce(int farmId, int produceId) =>
            db.Execute("DELETE FROM Produce WHERE ProduceID = @ProduceID AND FarmID = @FarmID",
                       new SqlParameter("@ProduceID", produceId),
                       new SqlParameter("@FarmID", farmId)) > 0;

        private static Farm MapFarm(SqlDataReader r) =>
            new Farm(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));

        private static void ValidateFarm(Farm farmData)
        {
            if (farmData == null) throw new ArgumentNullException(nameof(farmData));
            if (string.IsNullOrWhiteSpace(farmData.FarmName)) throw new ArgumentException("FarmName is required.");
        }
    }
}
