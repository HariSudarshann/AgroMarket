using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class StockReservationConflictException : Exception
    {
        public StockReservationConflictException() { }
        public StockReservationConflictException(string message) : base(message) { }
        public StockReservationConflictException(string message, Exception innerException) : base(message, innerException) { }
    }
}
