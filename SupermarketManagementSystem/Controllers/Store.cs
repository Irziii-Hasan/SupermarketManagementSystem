using SupermarketManagementSystem.Exceptions;
using SupermarketManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SupermarketManagementSystem.Controllers
{
    internal class Store
    {
        private List<Product> _productList;

        public Store()
        {
            _productList = new List<Product>();
        }

        public IReadOnlyList<Product> Products
        {
            get { return _productList.AsReadOnly(); }
        }
        public void AddProduct(Product product)
        {
            if (product == null) throw new ArgumentNullException("invalid product");
            bool isExist = _productList.Any(p => p.Id == product.Id);
            if (isExist)
            {
                throw new InvalidOperationException($"product with id: {product.Id} already exist");
            }

            _productList.Add(product);
            Console.WriteLine("Product successfully added");
        }

        public void GetAllProducts()
        {
            if (_productList.Count == 0)
            {
                Console.WriteLine("No products found.");
                return;
            }

            foreach (Product product in _productList)
            {
                Console.WriteLine(product);
            }
        }
        public void GetAvailableProducts()
        {
            Console.WriteLine("Products available at store");
            foreach (Product product in _productList)
            {
                if (product.IsAvailable)
                {
                    Console.WriteLine(product.ToString());
                }
            }
        }

        public Product GetProductById(int id)
        {
            var product = _productList.FirstOrDefault(p => p.Id == id);
            if (product == null) throw new ProductNotFoundException($"No product found with id: {id}");
            return product;
        }


        public List<Product> GetProductByName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName)) throw new ArgumentNullException("Product name cannot be empty");
            //if (productName == null) throw new ArgumentNullException("Product name cannot be empty");
            var searchedProducts = _productList.Where(p => p.Name.ToLower() == productName.ToLower()).ToList();
            //var searchedProducts = _productList.Where(p => p.Name.Equals(productName,StringComparison.OrdinalIgnoreCase)).ToList();

            if (searchedProducts.Count() == 0) throw new ProductNotFoundException($"No product found with name: {productName}");
            return searchedProducts;
        }

        public void UpdateProductStockQuantity(int id,  int quantity)
        {
            Product searchedProduct = GetProductById(id);
            searchedProduct.Quantity = quantity;
        }
        public void UpdateProductPrice(int id, decimal price)
        {
            Product searchedProduct = GetProductById(id);
            searchedProduct.Price = price;
            Console.WriteLine("Product price updated successfully");
        }

        public List<Product> GetProductWithLowerStock(int stockLimit)
        {
            return _productList.Where(p => p.Quantity < stockLimit).ToList();
        }
        
        public List<Product> GetProductsOrderByPrice()
        {
            var searchedProducts = _productList.OrderBy(p=> p.Price).ToList();
            if (searchedProducts.Count() == 0) throw new ProductNotFoundException("No product found in inventory");
            return searchedProducts;
        }

        public void GetMostExpensiveProduct()
        {
            if(_productList.Count == 0)
            {
                throw new ProductNotFoundException("No product found in the inventory");
            }
            var expensiveProduct = _productList.OrderByDescending(p => p.Price).FirstOrDefault();
            Console.WriteLine("Most Expensive Product:");
            Console.WriteLine(expensiveProduct);
        }

        public void GetTotalAvailableProducts()
        {
            int total = _productList.Count(p => p.IsAvailable);

            Console.WriteLine($"Total Available Products: {total}");
        }

        public void DisplayLowStockProducts()
        {
            var products = GetProductWithLowerStock(5);

            foreach (Product product in products)
            {
                Console.WriteLine(product);
            }
        }
    }
}
