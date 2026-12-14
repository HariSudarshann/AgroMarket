using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class ProduceDao : IProduceDao
    {
        public const string Columns =
            "ProduceID, FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public ProduceDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Produce GetProduceById(int produceId) =>
            db.Query($"SELECT {Columns} FROM Produce WHERE ProduceID = @ProduceID",
                     r => MapProduce(r), new SqlParameter("@ProduceID", produceId)).FirstOrDefault();

        public List<Produce> GetAllProduces() =>
            db.Query($"SELECT {Columns} FROM Produce ORDER BY ProduceID", r => MapProduce(r));

        public int AddProduce(Produce produceData)
        {
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Produce (FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate) " +
                "VALUES (@FarmID, @CropName, @QuantityKg, @PricePerKg, @HarvestDate, @BestBeforeDate); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                ToParameters(produceData)));
            produceData.ProduceID = newId;
            return newId;
        }

        public bool UpdateProduce(Produce produceData) =>
            db.Execute("UPDATE Produce SET FarmID = @FarmID, CropName = @CropName, QuantityKg = @QuantityKg, " +
                       "PricePerKg = @PricePerKg, HarvestDate = @HarvestDate, BestBeforeDate = @BestBeforeDate " +
                       "WHERE ProduceID = @ProduceID",
                       ToParameters(produceData)
                           .Append(new SqlParameter("@ProduceID", produceData.ProduceID))
                           .ToArray()) > 0;

        public bool DeleteProduce(int produceId) =>
            db.Execute("DELETE FROM Produce WHERE ProduceID = @ProduceID",
                       new SqlParameter("@ProduceID", produceId)) > 0;

        public bool DeleteProduceForFarm(int farmId, int produceId) =>
            db.Execute("DELETE FROM Produce WHERE ProduceID = @ProduceID AND FarmID = @FarmID",
                       new SqlParameter("@ProduceID", produceId),
                       new SqlParameter("@FarmID", farmId)) > 0;

        // Reduces stock only if the quantity is still 'expectedQty'. Returns true when exactly one row changed.
        public bool TryReduceStock(int produceId, decimal expectedQty, decimal kg) =>
            db.Execute("UPDATE Produce SET QuantityKg = QuantityKg - @Kg " +
                       "WHERE ProduceID = @ProduceID AND QuantityKg = @Expected",
                       new SqlParameter("@Kg", kg),
                       new SqlParameter("@ProduceID", produceId),
                       new SqlParameter("@Expected", expectedQty)) == 1;

        public void RestoreStock(int produceId, decimal kg) =>
            db.Execute("UPDATE Produce SET QuantityKg = QuantityKg + @Kg WHERE ProduceID = @ProduceID",
                       new SqlParameter("@Kg", kg),
                       new SqlParameter("@ProduceID", produceId));

        // Converts one database row into a Perishable or NonPerishable object.
        // 'start' is the column position where the Produce columns begin (used by the order item join).
        public static Produce MapProduce(SqlDataReader r, int start = 0) =>
            ProduceFactory.Create(r.GetInt32(start), r.GetInt32(start + 1), r.GetString(start + 2),
                                  r.GetDecimal(start + 3), r.GetDecimal(start + 4),
                                  r.GetDateTime(start + 5), r.GetDateTime(start + 6));

        private static SqlParameter[] ToParameters(Produce p) => new[]
        {
            new SqlParameter("@FarmID", p.FarmID),
            new SqlParameter("@CropName", p.CropName),
            new SqlParameter("@QuantityKg", p.QuantityKg),
            new SqlParameter("@PricePerKg", p.PricePerKg),
            new SqlParameter("@HarvestDate", p.HarvestDate),
            new SqlParameter("@BestBeforeDate", p.BestBeforeDate)
        };
    }
}