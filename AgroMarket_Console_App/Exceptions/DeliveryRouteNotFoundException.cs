using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class DeliveryRouteNotFoundException : Exception
    {
        public DeliveryRouteNotFoundException() { }
        public DeliveryRouteNotFoundException(string message) : base(message) { }
        public DeliveryRouteNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}   

