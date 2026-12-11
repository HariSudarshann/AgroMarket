using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class ProduceExpiredException : Exception
    {
        public ProduceExpiredException() { }
        public ProduceExpiredException(string message) : base(message) { }
        public ProduceExpiredException(string message, Exception innerException) : base(message, innerException) { }
    }
}
