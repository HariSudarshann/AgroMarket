using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class BuyerNotFoundException : Exception
    {
        public BuyerNotFoundException() { }
        public BuyerNotFoundException(string message) : base(message) { }
        public BuyerNotFoundException(string message, Exception innerException) : base(message, innerException) { }
    }
}
