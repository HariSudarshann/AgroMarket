using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class DeliveryRouteNotFoundException : Exception
    {
        public DeliveryRouteNotFoundException() { }
        public DeliveryRouteNotFoundException(string message) : base(message) { }
        public DeliveryRouteNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}   

