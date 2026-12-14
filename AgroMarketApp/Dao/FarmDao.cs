using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class FarmDao : IFarmDao
    {
        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public FarmDao()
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
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Farm (FarmName, Region, OwnerName) VALUES (@FarmName, @Region, @OwnerName); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                new SqlParameter("@FarmName", farmData.FarmName),
                new SqlParameter("@Region", farmData.Region),
                new SqlParameter("@OwnerName", farmData.OwnerName)));
            farmData.FarmID = newId;
            return newId;
        }

        public bool UpdateFarm(Farm farmData) =>
            db.Execute("UPDATE Farm SET FarmName = @FarmName, Region = @Region, OwnerName = @OwnerName " +
                       "WHERE FarmID = @FarmID",
                       new SqlParameter("@FarmName", farmData.FarmName),
                       new SqlParameter("@Region", farmData.Region),
                       new SqlParameter("@OwnerName", farmData.OwnerName),
                       new SqlParameter("@FarmID", farmData.FarmID)) > 0;

        public bool DeleteFarm(int farmId) =>
            db.Execute("DELETE FROM Farm WHERE FarmID = @FarmID",
                       new SqlParameter("@FarmID", farmId)) > 0;

        private static Farm MapFarm(SqlDataReader r) =>
            new Farm(r.GetInt32(0), r.GetString(1), r.GetString(2), r.GetString(3));
    }
}
