using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Exceptions
{
    internal class InvalidQuantityException : Exception
    {
        public InvalidQuantityException(string message)
        : base(message)
        {
        }
    }
}
