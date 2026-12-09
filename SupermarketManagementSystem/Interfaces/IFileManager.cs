
using SupermarketManagementSystem.Models;

namespace SupermarketManagementSystem.Interfaces
{
    internal interface IFileManager
    {
        void SaveProducts(List<Product> products);

        List<Product> LoadProducts();

        void SaveCustomers(List<Customer> customers);

        List<Customer> LoadCustomers();

        void SaveTransactions(List<Transaction> transactions);

        List<Transaction> LoadTransactions();

        void SaveReceipt(string receipt, int transactionId);
    }
}
