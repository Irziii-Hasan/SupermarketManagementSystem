using SupermarketManagementSystem.Exceptions;

namespace SupermarketManagementSystem.Models
{
    internal class CartItem
    {
        private int _quantity;
        private decimal _unitPrice;

        public CartItem(Product product, int quantity)
        {
            ArgumentNullException.ThrowIfNull(product);
            Product = product;
            Quantity = quantity;
            _unitPrice = product.Price;
        }

        public Product Product {  get; }
        public int Quantity {
            get
            {
                return _quantity;
            }
            set
            {
                if (value <= 0) throw new InvalidQuantityException("Quantity cannot be less than or equal to zero");
                if (value > Product.Quantity) throw new InvalidQuantityException("Quantity cannot be greater than available stock");
                _quantity = value;
            }
        }

        public decimal UnitPrice
        {
            get
            {
                return _unitPrice;
            }
            
        }
        public decimal Total
        {
            get
            {
                return _unitPrice * Quantity;
            }
        }
    }
}
