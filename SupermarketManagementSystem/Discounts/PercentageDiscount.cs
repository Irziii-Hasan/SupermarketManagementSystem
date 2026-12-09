using SupermarketManagementSystem.Exceptions;
using SupermarketManagementSystem.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Discounts
{
    internal class PercentageDiscount : IDiscount
    {
        decimal IDiscount.CalculateDiscount(decimal subtotal)
        {
            if(subtotal>= 10000)
            {
                return (subtotal / 100) * 10;
            }else if (subtotal >= 5000)
            {
                return (subtotal / 100) * 5;
            }
            else
            {
                return 0;
            }
            
        }
    }
}
