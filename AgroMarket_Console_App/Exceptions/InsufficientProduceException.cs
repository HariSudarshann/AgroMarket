using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class InsufficientProduceException : Exception
    {
        public InsufficientProduceException() { }
        public InsufficientProduceException(string message) : base(message) { }
        public InsufficientProduceException(string message, Exception innerException) : base(message, innerException) { }
    }
}
