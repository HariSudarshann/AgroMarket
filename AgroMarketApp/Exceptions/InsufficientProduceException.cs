using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class InsufficientProduceException : Exception
    {
        public InsufficientProduceException() { }
        public InsufficientProduceException(string message) : base(message) { }
        public InsufficientProduceException(string message, Exception innerException) : base(message, innerException) { }
    }
}
