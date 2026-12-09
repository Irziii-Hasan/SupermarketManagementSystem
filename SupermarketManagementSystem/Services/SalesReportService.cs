
using SupermarketManagementSystem.Models;

namespace SupermarketManagementSystem.Services
{
    internal class SalesReportService
    {
        public decimal GetTotalSales(IReadOnlyList<Transaction> transactions)
        {
            ArgumentNullException.ThrowIfNull(transactions);

            return transactions.Sum(t => t.FinalAmount);
        }

        public void GetTopThreeBestSellers(IReadOnlyList<Transaction> transactions)
        {
            ArgumentNullException.ThrowIfNull(transactions);

            var top3SellingProduct = transactions.SelectMany(t => t.Items)
                .GroupBy(item => item.ProductId)
                .OrderByDescending(group => group.Sum(i => i.Quantity))
                .Take(3);

             foreach(var item in top3SellingProduct)
            {
                Console.WriteLine($"Product: {item.First().ProductName}");
                Console.WriteLine($"Sold: {item.Sum(i=>i.Quantity)}");
                Console.WriteLine("----------------------");
            }
        }

        public void GetTransactionsByCustomerName(IReadOnlyList<Transaction> transactions, String customerName)
        {
            ArgumentNullException.ThrowIfNull(transactions);

            var searchedTransactions = transactions.Where(t => t.Customer.Name.Equals(customerName,StringComparison.OrdinalIgnoreCase));
            if (!searchedTransactions.Any())
            {
                Console.WriteLine("No transactions found for this customer.");
                return;
            }

            foreach (var transaction in searchedTransactions)
            {
                Console.WriteLine($"Transaction ID: {transaction.Id}");
                Console.WriteLine($"Customer: {transaction.Customer.Name}");
                Console.WriteLine($"Date: {transaction.TransactionDate}");
                Console.WriteLine($"Subtotal: Rs. {transaction.Subtotal}");
                Console.WriteLine($"Discount: Rs. {transaction.DiscountAmount}");
                Console.WriteLine($"Final Amount: Rs. {transaction.FinalAmount}");
                Console.WriteLine("--------------------------------");
            }
        }
    }
}
