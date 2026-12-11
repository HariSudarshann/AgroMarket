using AgroMarket_Console_App.Dao;
using AgroMarket_Console_App.Entity;
using AgroMarket_Console_App.Util;
using Microsoft.Data.SqlClient;


namespace AgroMarket_Console_App.Services
{
    public class DeliveryRouteService : IDeliveryRouteService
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

        public DeliveryRouteService()
        {
            connection = DBConnection.GetConnection();
            db = new DatabaseContext(connection);
        }

        public DeliveryRoute GetDeliveryRouteById(int deliveryRouteId) =>
            db.Query(RouteSelect + " WHERE dr.RouteID = @RouteID", MapRoute,
                     new SqlParameter("@RouteID", deliveryRouteId)).FirstOrDefault();

        public List<DeliveryRoute> GetAllDeliveryRoutes() =>
            db.Query(RouteSelect + " ORDER BY dr.RouteID", MapRoute);

        public int AddDeliveryRoute(DeliveryRoute deliveryRouteData)
        {
            ValidateRoute(deliveryRouteData);
            int newId = Convert.ToInt32(db.ExecuteScalar(
                "INSERT INTO DeliveryRoute (FarmID, BuyerID, DistanceKm, EstimatedHours) " +
                "VALUES (@FarmID, @BuyerID, @DistanceKm, @EstimatedHours); SELECT CAST(SCOPE_IDENTITY() AS INT);",
                RouteParameters(deliveryRouteData)));
            deliveryRouteData.RouteID = newId;
            return newId;
        }

        public bool UpdateDeliveryRoute(DeliveryRoute deliveryRouteData)
        {
            ValidateRoute(deliveryRouteData);
            return db.Execute(
                "UPDATE DeliveryRoute SET FarmID = @FarmID, BuyerID = @BuyerID, DistanceKm = @DistanceKm, " +
                "EstimatedHours = @EstimatedHours WHERE RouteID = @RouteID",
                RouteParameters(deliveryRouteData)
                    .Append(new SqlParameter("@RouteID", deliveryRouteData.RouteID))
                    .ToArray()) > 0;
        }

        public bool DeleteDeliveryRoute(int deliveryRouteId) =>
            db.Execute("DELETE FROM DeliveryRoute WHERE RouteID = @RouteID",
                       new SqlParameter("@RouteID", deliveryRouteId)) > 0;

        public (DateTime Earliest, DateTime Latest) EstimateDeliveryWindow(int deliveryRouteId, DateTime? departure = null)
        {
            DeliveryRoute route = GetDeliveryRouteById(deliveryRouteId)
                ?? throw new ArgumentException($"Delivery route {deliveryRouteId} was not found.");
            return route.EstimateDeliveryWindow(departure);
        }

        private static void ValidateRoute(DeliveryRoute route)
        {
            if (route?.Farm == null || route.Buyer == null)
                throw new ArgumentException("A delivery route needs both a farm and a buyer.");
            if (route.DistanceKm <= 0 || route.EstimatedHours <= 0)
                throw new ArgumentException("Distance and estimated hours must be greater than zero.");
        }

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
