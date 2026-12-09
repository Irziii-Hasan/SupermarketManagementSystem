using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Exceptions
{
    internal class InvalidStockQuantity : Exception
    {
        public InvalidStockQuantity(string message)
        :base(message)
        { 
        }
    }
}
