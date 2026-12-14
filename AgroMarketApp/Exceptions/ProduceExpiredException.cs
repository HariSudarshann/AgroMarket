using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class ProduceExpiredException : Exception
    {
        public ProduceExpiredException() { }
        public ProduceExpiredException(string message) : base(message) { }
        public ProduceExpiredException(string message, Exception innerException) : base(message, innerException) { }
    }
}
