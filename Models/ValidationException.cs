using System;

namespace OddsParser.Models
{
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) {}
    }
}