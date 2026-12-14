using AgroMarketApp.Dao;
using AgroMarketApp.Entity;

namespace AgroMarketApp.Services
{
    public class DeliveryRouteService : IDeliveryRouteService
    {
        private readonly IDeliveryRouteDao _routeDao;

        public DeliveryRouteService() : this(new DeliveryRouteDao()) { }

        public DeliveryRouteService(IDeliveryRouteDao routeDao)
        {
            this._routeDao = routeDao ?? throw new ArgumentNullException(nameof(routeDao));
        }

        public DeliveryRoute GetDeliveryRouteById(int routeId) => _routeDao.GetDeliveryRouteById(routeId);

        public List<DeliveryRoute> GetAllDeliveryRoutes() => _routeDao.GetAllDeliveryRoutes();

        public int AddDeliveryRoute(DeliveryRoute routeData)
        {
            ValidateRoute(routeData);
            return _routeDao.AddDeliveryRoute(routeData);
        }

        public bool UpdateDeliveryRoute(DeliveryRoute routeData)
        {
            ValidateRoute(routeData);
            return _routeDao.UpdateDeliveryRoute(routeData);
        }

        public bool DeleteDeliveryRoute(int routeId) => _routeDao.DeleteDeliveryRoute(routeId);

        public (DateTime Earliest, DateTime Latest) EstimateDeliveryWindow(int routeId, DateTime? departure = null)
        {
            DeliveryRoute route = _routeDao.GetDeliveryRouteById(routeId)
                ?? throw new ArgumentException($"Delivery route {routeId} was not found.");
            return route.EstimateDeliveryWindow(departure);
        }

        public bool RouteExists(int farmId, int buyerId) => _routeDao.RouteExists(farmId, buyerId);

        private static void ValidateRoute(DeliveryRoute route)
        {
            if (route?.Farm == null || route.Buyer == null)
                throw new ArgumentException("A delivery route needs both a farm and a buyer.");
            if (route.DistanceKm <= 0 || route.EstimatedHours <= 0)
                throw new ArgumentException("Distance and estimated hours must be greater than zero.");
        }
    }
}