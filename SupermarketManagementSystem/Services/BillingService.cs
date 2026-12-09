using SupermarketManagementSystem.Discounts;
using SupermarketManagementSystem.Exceptions;
using SupermarketManagementSystem.Interfaces;
using SupermarketManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Services
{
    internal class BillingService
    {
        private List<Transaction> _transactions = new List<Transaction>();

        public IReadOnlyList<Transaction> Transactions
        {
            get { return _transactions.AsReadOnly(); }
        }

        public BillingService(List<Transaction>? transactions = null)
        {
            _transactions = transactions ?? new List<Transaction>();
        }

        public string Checkout(ShoppingCart cart)
        {
            ArgumentNullException.ThrowIfNull(cart);

            if (cart.CartItems.Count == 0)
                throw new CartItemNotFoundException("Shopping cart is empty");

            // Validate stock
            foreach (CartItem item in cart.CartItems)
            {
                if (item.Quantity > item.Product.Quantity)
                {
                    throw new InvalidQuantityException(
                        $"Insufficient stock for {item.Product.Name}");
                }
            }

            // Create transaction items
            List<TransactionItem> transactionItems = cart.CartItems
                .Select(item => new TransactionItem(item))
                .ToList();

            // Calculate subtotal
            decimal subtotal = cart.GetSubtotal();

            // Apply discount
            IDiscount discountStrategy;

            if (subtotal > 5000)
                discountStrategy = new PercentageDiscount();
            else
                discountStrategy = new NoDiscount();

            decimal discountAmount = discountStrategy.CalculateDiscount(subtotal);
            decimal netAmount = subtotal - discountAmount;

            // Create ONE transaction per checkout
            Transaction transaction = new Transaction(
                cart.Customer,
                transactionItems,
                subtotal,
                discountAmount,
                netAmount
            );

            _transactions.Add(transaction);

            // Update stock
            foreach (CartItem item in cart.CartItems)
            {
                item.Product.Quantity -= item.Quantity;
            }

            // Generate receipt
            return GenerateReceipt(cart, subtotal, discountAmount, netAmount);
        }

        public void GetTransactionHistory()
        {
            if (_transactions.Count == 0)
            {
                Console.WriteLine("No transaction history found.");
                return;
            }

            foreach (Transaction transaction in _transactions)
            {
                Console.WriteLine("========== TRANSACTION ==========");
                Console.WriteLine($"Transaction ID: {transaction.Id}");
                Console.WriteLine($"Customer: {transaction.Customer.Name}");
                Console.WriteLine($"Date: {transaction.TransactionDate}");

                foreach (TransactionItem item in transaction.Items)
                {
                    Console.WriteLine(
                        $"{item.ProductName} x {item.Quantity} " +
                        $"@ Rs. {item.UnitPrice} = Rs. {item.Total}"
                    );
                }

                Console.WriteLine($"Subtotal: Rs. {transaction.Subtotal}");
                Console.WriteLine($"Discount: Rs. {transaction.DiscountAmount}");
                Console.WriteLine($"Final Amount: Rs. {transaction.FinalAmount}");
                Console.WriteLine("==================================");
            }
        }
        private string GenerateReceipt(ShoppingCart cart , decimal subtotal, decimal discountAmount, decimal netAmount)
        {
            StringBuilder receipt = new StringBuilder();

            receipt.AppendLine("========== CITY MART ==========");
            receipt.AppendLine($"Customer: {cart.Customer.Name}");
            receipt.AppendLine($"Phone: {cart.Customer.PhoneNumber}");
            receipt.AppendLine("--------------------------------");

            foreach (var item in cart.CartItems)
            {
                receipt.AppendLine(
                    $"{item.Product.Name} x {item.Quantity} = Rs. {item.Total}"
                );
            }

            receipt.AppendLine("--------------------------------");
            receipt.AppendLine($"Subtotal: Rs. {subtotal}");
            receipt.AppendLine($"Discount: Rs. {discountAmount}");
            receipt.AppendLine($"Final Amount: Rs. {netAmount}");
            receipt.AppendLine("================================");
            receipt.AppendLine("Thank you for shopping!");

            return receipt.ToString();
        }
    }
}
