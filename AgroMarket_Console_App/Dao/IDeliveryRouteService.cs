using AgroMarket_Console_App.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Dao
{
    public interface IDeliveryRouteService
    {
        DeliveryRoute GetDeliveryRouteById(int deliveryRouteId);
        List<DeliveryRoute> GetAllDeliveryRoutes();
        int AddDeliveryRoute(DeliveryRoute deliveryRouteData);
        bool UpdateDeliveryRoute(DeliveryRoute deliveryRouteData);
        bool DeleteDeliveryRoute(int deliveryRouteId);

        // Domain operation from the DeliveryRoute class table
        (DateTime Earliest, DateTime Latest) EstimateDeliveryWindow(int deliveryRouteId, DateTime? departure = null);
    }
}
