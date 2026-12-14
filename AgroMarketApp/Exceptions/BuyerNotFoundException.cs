using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class BuyerNotFoundException : Exception
    {
        public BuyerNotFoundException() { }
        public BuyerNotFoundException(string message) : base(message) { }
        public BuyerNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}
