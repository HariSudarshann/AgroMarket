using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Exceptions;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;
using System.Threading;


namespace AgroMarket_Console_App.Services
{
    public class ProduceService : IProduceService
    {
        private const int MaxAttempts = 3;

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public ProduceService()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public Produce GetProduceById(int produceId) =>
            db.Query($"SELECT {ProduceFactory.Columns} FROM Produce WHERE ProduceID = @ProduceID",
                     r => ProduceFactory.FromReader(r),
                     new SqlParameter("@ProduceID", produceId)).FirstOrDefault();

        public List<Produce> GetAllProduces() =>
            db.Query($"SELECT {ProduceFactory.Columns} FROM Produce ORDER BY ProduceID",
                     r => ProduceFactory.FromReader(r));

        public int AddProduce(Produce produceData)
        {
            if (produceData == null) throw new ArgumentNullException(nameof(produceData));

            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO Produce (FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate) " +
                "VALUES (@FarmID, @CropName, @QuantityKg, @PricePerKg, @HarvestDate, @BestBeforeDate); " +
                "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                ProduceFactory.ToParameters(produceData)));
            produceData.ProduceID = newId;
            return newId;
        }

        public bool UpdateProduce(Produce produceData)
        {
            if (produceData == null) throw new ArgumentNullException(nameof(produceData));

            return db.Execute(
                "UPDATE Produce SET FarmID = @FarmID, CropName = @CropName, QuantityKg = @QuantityKg, " +
                "PricePerKg = @PricePerKg, HarvestDate = @HarvestDate, BestBeforeDate = @BestBeforeDate " +
                "WHERE ProduceID = @ProduceID",
                ProduceFactory.ToParameters(produceData)
                    .Append(new SqlParameter("@ProduceID", produceData.ProduceID))
                    .ToArray()) > 0;
        }

        public bool DeleteProduce(int produceId) =>
            db.Execute("DELETE FROM Produce WHERE ProduceID = @ProduceID",
                       new SqlParameter("@ProduceID", produceId)) > 0;

        // Reserves stock using optimistic concurrency: the update only applies if the quantity
        // is still the value we read. If another order changed it, read again and retry.
        public void ReduceStock(int produceId, decimal kg)
        {
            if (kg <= 0) throw new ArgumentOutOfRangeException(nameof(kg), "Quantity must be greater than zero.");

            for (int attempt = 1; attempt <= MaxAttempts; attempt++)
            {
                Produce current = GetProduceById(produceId)
                    ?? throw new InvalidOperationException($"Produce {produceId} was not found.");

                if (current.QuantityKg < kg)
                    throw new InsufficientProduceException(
                        $"Only {current.QuantityKg} kg of {current.CropName} is listed; {kg} kg requested.");

                int rows = db.Execute(
                    "UPDATE Produce SET QuantityKg = QuantityKg - @Kg " +
                    "WHERE ProduceID = @ProduceID AND QuantityKg = @Expected",
                    new SqlParameter("@Kg", kg),
                    new SqlParameter("@ProduceID", produceId),
                    new SqlParameter("@Expected", current.QuantityKg));

                if (rows == 1) return;

                Thread.Sleep(50 * attempt);   // another order changed the row; wait and retry
            }

            throw new StockReservationConflictException(
                $"Stock for produce {produceId} kept changing; the reservation was abandoned after {MaxAttempts} attempts.");
        }
    }
}
