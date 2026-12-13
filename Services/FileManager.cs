
using SupermarketManagementSystem.Interfaces;
using SupermarketManagementSystem.Models;
using System.Text.Json;

namespace SupermarketManagementSystem.Services
{
    internal class FileManager : IFileManager
    {
        private readonly string _storagePath = "Storage";
        private readonly string _productsFile = "Products.json";
        private readonly string _customersFile = "Customers.json";
        private readonly string _transactionsFile = "Transactions.json";

        private readonly JsonSerializerOptions _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        public List<Customer> LoadCustomers()
        {
            string filePath = Path.Combine(_storagePath, _customersFile);

            if (!File.Exists(filePath))
                return new List<Customer>();

            try
            {
                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Customer>>(json)
                       ?? new List<Customer>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Customers.json contains invalid JSON data.", ex);
            }
            catch (IOException ex)
            {
                throw new IOException(
                    "Unable to read Customers.json.", ex);
            }
        }

        public List<Product> LoadProducts()
        {
            string filePath = Path.Combine(_storagePath, _productsFile);

            if (!File.Exists(filePath))
                return new List<Product>();

            try
            {
                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Product>>(json)
                       ?? new List<Product>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Products.json contains invalid JSON data.", ex);
            }
            catch (IOException ex)
            {
                throw new IOException(
                    "Unable to read Products.json.", ex);
            }
        }

        public List<Transaction> LoadTransactions()
        {
            string filePath = Path.Combine(_storagePath, _transactionsFile);

            if (!File.Exists(filePath))
                return new List<Transaction>();

            try
            {
                string json = File.ReadAllText(filePath);

                return JsonSerializer.Deserialize<List<Transaction>>(json)
                       ?? new List<Transaction>();
            }
            catch (JsonException ex)
            {
                throw new InvalidDataException(
                    "Transactions.json contains invalid JSON data.", ex);
            }
            catch (IOException ex)
            {
                throw new IOException(
                    "Unable to read Transactions.json.", ex);
            }
        }

        public void SaveCustomers(List<Customer> customers)
        {
            ArgumentNullException.ThrowIfNull(customers);

            Directory.CreateDirectory(_storagePath);

            string filePath = Path.Combine(_storagePath, _customersFile);

            string json = JsonSerializer.Serialize(customers, _options);

            File.WriteAllText(filePath, json);
        }

        public void SaveProducts(List<Product> products)
        {
            ArgumentNullException.ThrowIfNull(products);

            Directory.CreateDirectory(_storagePath);

            string filePath = Path.Combine(_storagePath, _productsFile);

            string json = JsonSerializer.Serialize(products, _options);

            File.WriteAllText(filePath, json);
        }

        public void SaveTransactions(List<Transaction> transactions)
        {
            ArgumentNullException.ThrowIfNull(transactions);

            Directory.CreateDirectory(_storagePath);

            string filePath = Path.Combine(_storagePath, _transactionsFile);

            string json = JsonSerializer.Serialize(transactions, _options);

            File.WriteAllText(filePath, json);
        }

        public void SaveReceipt(string receipt, int transactionId)
        {
            ArgumentNullException.ThrowIfNull(receipt);

            string receiptFolder = Path.Combine(_storagePath, "Receipts");

            Directory.CreateDirectory(receiptFolder);

            string fileName = $"Receipt_{transactionId}.txt";

            string filePath = Path.Combine(receiptFolder, fileName);

            File.WriteAllText(filePath, receipt);
        }
    }
}
