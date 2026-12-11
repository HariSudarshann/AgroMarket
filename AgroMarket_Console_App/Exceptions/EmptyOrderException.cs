using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarket_Console_App.Exceptions
{
    public class EmptyOrderException : Exception
    {
        public EmptyOrderException() { }
        public EmptyOrderException(string message) : base(message) { }
        public EmptyOrderException(string message, Exception innerException) : base(message, innerException) { }
    }
}
