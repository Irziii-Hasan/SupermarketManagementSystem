
using System.Text.Json.Serialization;

namespace SupermarketManagementSystem.Models
{
    internal class TransactionItem
    {
        [JsonInclude]
        public int ProductId { get; private set; }

        [JsonInclude]
        public string ProductName { get; private set; }

        [JsonInclude]
        public decimal UnitPrice { get; private set; }

        [JsonInclude]
        public int Quantity { get; private set; }

        public decimal Total
        {
            get { return UnitPrice * Quantity; }
        }

        public TransactionItem()
        {
        }
        public TransactionItem(CartItem cartItem)
        {
            ArgumentNullException.ThrowIfNull(cartItem);

            ProductId = cartItem.Product.Id;
            ProductName = cartItem.Product.Name;
            UnitPrice = cartItem.UnitPrice;
            Quantity = cartItem.Quantity;
        }
    }
}
