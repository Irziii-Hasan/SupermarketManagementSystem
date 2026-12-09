using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Exceptions
{
    internal class CartItemNotFoundException : Exception
    {
        public CartItemNotFoundException(string message)
        :base(message)
        { 
        }
}
}
