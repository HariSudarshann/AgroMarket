using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public interface IDeliveryRouteService
    {
        DeliveryRoute GetDeliveryRouteById(int routeId);
        List<DeliveryRoute> GetAllDeliveryRoutes();
        int AddDeliveryRoute(DeliveryRoute routeData);
        bool UpdateDeliveryRoute(DeliveryRoute routeData);
        bool DeleteDeliveryRoute(int routeId);

        // Domain operation from the DeliveryRoute class table
        (DateTime Earliest, DateTime Latest) EstimateDeliveryWindow(int routeId, DateTime? departure = null);

        bool RouteExists(int farmId, int buyerId);
    }
}