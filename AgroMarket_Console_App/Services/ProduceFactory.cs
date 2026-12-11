using AgroMarket_Console_App.Entity;
using Microsoft.Data.SqlClient;

namespace AgroMarket_Console_App.Services
{
    public static class ProduceFactory
    {
        public const int PerishableMaxShelfLifeDays = 30;

        public const string Columns =
            "ProduceID, FarmID, CropName, QuantityKg, PricePerKg, HarvestDate, BestBeforeDate";

        public static Produce Create(int produceId, int farmId, string cropName, decimal quantityKg,
                                     decimal pricePerKg, DateTime harvestDate, DateTime bestBeforeDate)
        {
            int shelfLife = (bestBeforeDate.Date - harvestDate.Date).Days;
            if (shelfLife <= PerishableMaxShelfLifeDays)
            {
                return new Perishable(produceId, farmId, cropName, quantityKg, pricePerKg,
                                      harvestDate, bestBeforeDate, Math.Max(shelfLife, 1));
            }
            return new NonPerishable(produceId, farmId, cropName, quantityKg, pricePerKg,
                                     harvestDate, bestBeforeDate);
        }

        // Reads 7 columns starting at 'start' (default 0) in the order of Columns.
        public static Produce FromReader(SqlDataReader r, int start = 0) =>
            Create(r.GetInt32(start), r.GetInt32(start + 1), r.GetString(start + 2),
                   r.GetDecimal(start + 3), r.GetDecimal(start + 4),
                   r.GetDateTime(start + 5), r.GetDateTime(start + 6));

        // Parameters for INSERT / UPDATE (without ProduceID).
        public static SqlParameter[] ToParameters(Produce p) => new[]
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
