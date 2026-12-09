using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Exceptions
{
    internal class InvalidDiscountRequestException : Exception
    {
        public InvalidDiscountRequestException(String message) : base(message) { }
    }
}
