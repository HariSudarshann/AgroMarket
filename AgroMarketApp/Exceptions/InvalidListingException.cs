using System;
using System.Collections.Generic;
using System.Text;

namespace AgroMarketApp.Exceptions
{
    public class InvalidListingException : Exception
    {
        public InvalidListingException() { }
        public InvalidListingException(string message) : base(message) { }
        public InvalidListingException(string message, Exception innerException) : base(message, innerException) { }
    }
}
