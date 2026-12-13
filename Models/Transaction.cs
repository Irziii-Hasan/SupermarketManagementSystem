
using System.Text.Json.Serialization;

namespace SupermarketManagementSystem.Models
{
    internal class Transaction
    {
        private static int _counter = 1;

        [JsonInclude]
        public int Id
        {
            get;
            private set
            {
                field = value;

                if (_counter <= value)
                    _counter = value + 1;
            }
        }
        [JsonInclude]
        public Customer Customer { get; private set; }

        [JsonInclude]
        public DateTime TransactionDate { get; private set; }

        [JsonInclude]
        public IReadOnlyList<TransactionItem> Items { get; private set; }

        [JsonInclude]
        public decimal Subtotal { get; private set; }

        [JsonInclude]
        public decimal DiscountAmount { get; private set; }

        [JsonInclude]
        public decimal FinalAmount { get; private set; }

        public Transaction()
        {
        }
        public Transaction(Customer customer, List<TransactionItem> items, decimal subtotal, decimal discountAmount, decimal finalAmount)
        {
            ArgumentNullException.ThrowIfNull(customer);
            ArgumentNullException.ThrowIfNull(items);

            if (items.Count == 0)
                throw new ArgumentException("Transaction must contain at least one item.");

            Id = _counter++;
            Customer = customer;
            TransactionDate = DateTime.Now;
            Items = items.AsReadOnly();

            Subtotal = subtotal;
            DiscountAmount = discountAmount;
            FinalAmount = finalAmount;
        }
    }
}
