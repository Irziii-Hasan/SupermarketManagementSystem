
using SupermarketManagementSystem.Exceptions;
using System.Text.Json.Serialization;

namespace SupermarketManagementSystem.Models
{
    public class Product
    {
        private static int _counter = 1;

        private int _id;
        private int _quantity;
        private decimal _price;

        public Product()
        {
        }

        public Product(string name, decimal price, int quantity)
        {
            if (price < 0)
            {
                throw new ArgumentException("price must be in positive");
            }

            if (quantity < 0)
            {
                throw new InvalidStockQuantity("quantity cannot be in negative");
            }

            _id = _counter;
            Name = name;
            Price = price;
            Quantity = quantity;
            _counter++;
        }

        [JsonInclude]
        public int Id
        {
            get { return _id; }
            private set
            {
                _id = value;

                if (_counter <= value)
                {
                    _counter = value + 1;
                }
            }
        }

        public string Name { get; set; }

        public decimal Price
        {
            get
            {
                return _price;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("price must be in positive");
                }

                _price = value;
            }
        }

        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                if (value >= 0)
                {
                    _quantity = value;
                }
                else
                {
                    throw new InvalidStockQuantity("Stock quantity must be greater than Zero");
                }
            }
        }

        public bool IsAvailable
        {
            get
            {
                return _quantity > 0;
            }
        }

        public override string ToString()
        {
            return $"id: {Id}\n" +
                $"Name: {Name}\n" +
                $"price: {Price}\n" +
                $"StockQn: {Quantity}\n";
        }
    }
}
