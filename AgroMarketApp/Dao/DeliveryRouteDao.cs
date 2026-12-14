using AgroMarketApp.Entity;
using AgroMarketApp.Util;
using Microsoft.Data.SqlClient;

namespace AgroMarketApp.Dao
{
    public class DeliveryRouteDao : IDeliveryRouteDao
    {
        private const string RouteSelect =
            "SELECT dr.RouteID, dr.DistanceKm, dr.EstimatedHours, " +
            "f.FarmID, f.FarmName, f.Region, f.OwnerName, " +
            "b.BuyerID, b.BusinessName, b.ContactEmail, b.City " +
            "FROM DeliveryRoute dr " +
            "JOIN Farm f ON f.FarmID = dr.FarmID " +
            "JOIN Buyer b ON b.BuyerID = dr.BuyerID";

        private static SqlConnection connection;
        private readonly DatabaseContext db;

        public DeliveryRouteDao()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public DeliveryRoute GetDeliveryRouteById(int routeId) =>
            db.Query(RouteSelect + " WHERE dr.RouteID = @RouteID", MapRoute,
                     new SqlParameter("@RouteID", routeId)).FirstOrDefault();

        public List<DeliveryRoute> GetAllDeliveryRoutes() =>
            db.Query(RouteSelect + " ORDER BY dr.RouteID", MapRoute);

        public int AddDeliveryRoute(DeliveryRoute routeData)
        {
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO DeliveryRoute (FarmID, BuyerID, DistanceKm, EstimatedHours) " +
                "VALUES (@FarmID, @BuyerID, @DistanceKm, @EstimatedHours); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                RouteParameters(routeData)));
            routeData.RouteID = newId;
            return newId;
        }

        public bool UpdateDeliveryRoute(DeliveryRoute routeData) =>
            db.Execute("UPDATE DeliveryRoute SET FarmID = @FarmID, BuyerID = @BuyerID, " +
                       "DistanceKm = @DistanceKm, EstimatedHours = @EstimatedHours WHERE RouteID = @RouteID",
                       RouteParameters(routeData)
                           .Append(new SqlParameter("@RouteID", routeData.RouteID))
                           .ToArray()) > 0;

        public bool DeleteDeliveryRoute(int routeId) =>
            db.Execute("DELETE FROM DeliveryRoute WHERE RouteID = @RouteID",
                       new SqlParameter("@RouteID", routeId)) > 0;

        public bool RouteExists(int farmId, int buyerId) =>
            Convert.ToInt32(db.ExecuteScalar(
                "SELECT COUNT(*) FROM DeliveryRoute WHERE FarmID = @FarmID AND BuyerID = @BuyerID",
                new SqlParameter("@FarmID", farmId),
                new SqlParameter("@BuyerID", buyerId))) > 0;

        private static SqlParameter[] RouteParameters(DeliveryRoute r) => new[]
        {
            new SqlParameter("@FarmID", r.Farm.FarmID),
            new SqlParameter("@BuyerID", r.Buyer.BuyerID),
            new SqlParameter("@DistanceKm", r.DistanceKm),
            new SqlParameter("@EstimatedHours", r.EstimatedHours)
        };

        private static DeliveryRoute MapRoute(SqlDataReader r) => new DeliveryRoute(
            r.GetInt32(0),
            new Farm(r.GetInt32(3), r.GetString(4), r.GetString(5), r.GetString(6)),
            new Buyer(r.GetInt32(7), r.GetString(8), r.GetString(9), r.GetString(10)),
            r.GetDecimal(1),
            r.GetDecimal(2));
    }
}