using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class StockReservationConflictException : Exception
    {
        public StockReservationConflictException() { }
        public StockReservationConflictException(string message) : base(message) { }
        public StockReservationConflictException(string message, Exception innerException) : base(message, innerException) { }
    }
}
