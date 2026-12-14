using AgroMarketApp.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Dao
{
    public interface IDeliveryRouteDao
    {
        DeliveryRoute GetDeliveryRouteById(int routeId);   // returns null when not found
        List<DeliveryRoute> GetAllDeliveryRoutes();
        int AddDeliveryRoute(DeliveryRoute routeData);
        bool UpdateDeliveryRoute(DeliveryRoute routeData);
        bool DeleteDeliveryRoute(int routeId);
        bool RouteExists(int farmId, int buyerId);
    }
}
