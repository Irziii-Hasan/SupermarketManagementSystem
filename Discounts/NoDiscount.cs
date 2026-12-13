using SupermarketManagementSystem.Interfaces;

namespace SupermarketManagementSystem.Discounts
{
    internal class NoDiscount : IDiscount
    {
        decimal IDiscount.CalculateDiscount(decimal subtotal)
        {
            return 0;
        }
    }
}
