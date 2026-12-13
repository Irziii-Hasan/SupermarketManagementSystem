
using SupermarketManagementSystem.Exceptions;

namespace SupermarketManagementSystem.Models
{
    internal class ShoppingCart
    {
        private List<CartItem> _cartItems;

        public ShoppingCart(Customer customer)
        {
            ArgumentNullException.ThrowIfNull(customer);

            Customer = customer;
            _cartItems = new List<CartItem>();
        }

        public Customer Customer { get; }

        // Added property
        public IReadOnlyList<CartItem> CartItems => _cartItems.AsReadOnly();

        public void AddItemToCart(CartItem item)
        {
            ArgumentNullException.ThrowIfNull(item);

            var searchedItem = _cartItems.FirstOrDefault(
                p => p.Product.Id == item.Product.Id
            );

            if (searchedItem == null)
            {
                _cartItems.Add(item);
            }
            else
            {
                if (searchedItem.Quantity + item.Quantity > searchedItem.Product.Quantity)
                {
                    throw new InvalidQuantityException(
                        "The buying product quantity is exceeding the stock limit"
                    );
                }

                searchedItem.Quantity += item.Quantity;
            }
        }

        public void RemoveItemFromCart(int productId)
        {
            var searchedItem = _cartItems.FirstOrDefault(
                p => p.Product.Id == productId
            );

            if (searchedItem == null)
                throw new CartItemNotFoundException(
                    $"No item found in a cart with id: {productId}"
                );

            _cartItems.Remove(searchedItem);
        }

        public void GetAllCartItems()
        {
            foreach (var item in _cartItems)
            {
                Console.WriteLine(
                    $"{item.Product.Id} - {item.Product.Name} - {item.UnitPrice}\n" +
                    $"Quantity - {item.Quantity} - Total - {item.Total}"
                );
            }
        }

        public decimal GetSubtotal()
        {
            return _cartItems.Sum(p => p.Total);
        }

        public void ClearCart()
        {
            _cartItems.Clear();
        }
    }
}
